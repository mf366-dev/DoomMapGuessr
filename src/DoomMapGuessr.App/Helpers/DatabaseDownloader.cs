using System;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using DoomMapGuessr.Services.Cache;
using DoomMapGuessr.Services.Cache.Abstractions;
using DoomMapGuessr.Services.Settings;


namespace DoomMapGuessr.Helpers;

internal static class DatabaseDownloader
{
    public static async Task<DatabaseFetchResult> DownloadSqliteDatabaseAsync(string databaseSource, string dateOfLastUpdate, string cachedDatabaseEntryName)
    {
        ArgumentException.ThrowIfNullOrEmpty(databaseSource);
        ArgumentException.ThrowIfNullOrEmpty(dateOfLastUpdate);

        IIniSettingsService settings = ApplicationServices.Get<IIniSettingsService>();
        IFullCachingService cache = ApplicationServices.Get<IFullCachingService>();

        long dateOfLastCheck = settings.GetInt64("Database.DateOfLastCheck");
        bool databaseCacheExists = cache.Exists(cachedDatabaseEntryName);

        try
        {
            var dateOfLastUpdateSource = new Uri(dateOfLastUpdate);
            string dateOfLastUpdateString = (await DatabaseFetcher.FetchStringAsync(dateOfLastUpdateSource, CancellationToken.None).ConfigureAwait(false)).Trim();
            long dateOfLastDatabaseUpdate = Int64.Parse(dateOfLastUpdateString, CultureInfo.InvariantCulture);

            if (dateOfLastDatabaseUpdate - dateOfLastCheck < 1 && databaseCacheExists)
                throw new DummyException("Use cached database instead");

            var databaseSourceUri = new Uri(databaseSource);
            byte[] databaseBytes = await DatabaseFetcher.FetchBytesAsync(databaseSourceUri, CancellationToken.None).ConfigureAwait(false);
            await cache.SetAsync(cachedDatabaseEntryName, databaseBytes, CacheTarget.Persistent).ConfigureAwait(false);
            settings.SetValue("Database.DateOfLastCheck", DateTime.UtcNow.Ticks);

            await settings.SaveAsync().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is HttpRequestException or OverflowException or FormatException or DummyException)
        {
            if (await cache.GetBytesAsync(cachedDatabaseEntryName).ConfigureAwait(false) is null)
                return DatabaseFetchResult.CheckErrorNoCache; // critical error
        }

        return DatabaseFetchResult.CheckAndCache;
    }
}
