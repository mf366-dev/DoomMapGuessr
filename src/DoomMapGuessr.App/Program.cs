/*
 * ________                   ______  ___           _________
 * ___  ___\_______________ _____   |/ _/_____________  ____/__  ________________________
 * __  / /_/ ___\ ___\  __ `___\  /|_/ /  __ `/_  ___\ / ___  / /_/ __\  ___/  ___/  ___/
 * _  /_/ / /_////_/_/ / / / /_/ /  / // /_/ /_  /_////_/ // /_/ /  __(__  )(__  )  /
 * /_____/\____\____/_/ /_/ /_/_/  /_/ \__,_/_  .___\____/ \__,_/\___/____//____//_/
 *                                           /_/
 *
 * Copyright (c) 2024-2026 Matthew
 * MIT License
 *
 * DoomMapGuessr - the geo-guessing game of DOOM
 *
 */

using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Avalonia;

using DoomMapGuessr.Data.Connection;
using DoomMapGuessr.Helpers;
using DoomMapGuessr.Models;
using DoomMapGuessr.Services;
using DoomMapGuessr.Services.Cache;
using DoomMapGuessr.Services.Cache.Abstractions;
using DoomMapGuessr.Services.Settings;
using DoomMapGuessr.ViewModels;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace DoomMapGuessr;

#pragma warning disable CA1515
// ReSharper disable once ConvertToStaticClass
public sealed class Program

{
    private const string TRUE = "1";

    private const string FALSE = "0";

    private const string DB_URL = "https://raw.githubusercontent.com/MF366-Coding/DoomMapGuessr/refs/heads/main/data/MAPDAT4.db";

    private const string DB_DOLU_URL = "https://raw.githubusercontent.com/MF366-Coding/DoomMapGuessr/refs/heads/main/data/MAPDAT4.dolu";

    private const string CACHED_DB_ENTRYNAME = "__0";

    public static IHost Host { get; private set; } = null!;

    public static string AppDataDirectory => Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dev.mf366.doommapguessr");

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
                  .UsePlatformDetect()
                  .WithInterFont()
                  .LogToTrace();

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder(args)
                 .ConfigureServices((
                                        ctx,
                                        services
                                    ) =>
                                    {
                                        services.AddSingleton<ISettingsService>(_ => new IniSettingsService(Path.Join(AppDataDirectory, "config.ini")));

                                        services.AddSingleton<IFullCachingService>(_ => new CachingService(Path.Join(AppDataDirectory, "AppCache")));

                                        services.AddSingleton<MainWindowViewModel>();
                                        services.AddSingleton<HomePageViewModel>();
                                        services.AddSingleton<ClassicModeViewModel>();
                                        services.AddSingleton<PrecisionModeViewModel>();
                                        services.AddSingleton<AchievementsUnlockablesViewModel>();
                                        services.AddSingleton<SettingsPageViewModel>();

                                        services.AddSingleton<SqLiteConnectionFactory>();

                                        // MainWindowViewModel is both the view model and the navigation service
                                        services.AddSingleton<INavigationService>(s => s.GetRequiredService<MainWindowViewModel>());
                                    }
                 );

    private static void PrepareApplicationSettingsInternally(ISettingsService settings)
    {

        #region Language Settings

        if (!settings.Contains("Language.?"))
            settings.Set<string?>("Language.*", null);

        if (!settings.Contains("Language.Culture") ||
            !CultureInfo.GetCultures(CultureTypes.AllCultures)
                        .Any(c => String.Equals(
                                 settings.GetString("Language.Culture"),
                                 c.Name,
                                 StringComparison.OrdinalIgnoreCase
                             )
                        )
           )
        {
            settings.Set(
                "Language.Culture",
                App.AllowedCultures.Contains(App.SystemCulture.Name, StringComparer.OrdinalIgnoreCase)
                    ? App.SystemCulture.Name
                    : App.AllowedCultures[0]
            );
        }

        #endregion

        #region GUI Settings

        if (!settings.Contains("GUI.?"))
            settings.Set<string?>("GUI.*", null);

        string? followSystem = settings.GetString("GUI.FollowSystem");

        if (!settings.Contains("GUI.FollowSystem") || (followSystem != FALSE && followSystem != TRUE))
            settings.Set("GUI.FollowSystem", 1);

        string? darkTheme = settings.GetString("GUI.DarkTheme");

        if (!settings.Contains("GUI.DarkTheme") || (darkTheme != FALSE && darkTheme != TRUE))
            settings.Set("GUI.DarkTheme", 1);

        string? blurEffects = settings.GetString("GUI.BlurEffects");

        if (!settings.Contains("GUI.BlurEffects") || (blurEffects != FALSE && blurEffects != TRUE))
            settings.Set("GUI.BlurEffects", 1);

        #endregion

        #region Database Settings

        if (!settings.Contains("Database.?"))
            settings.Set<string?>("Database.*", null);

        if (!settings.Contains("Database.DateOfLastCheck") || settings.GetInt64("Database.DateOfLastCheck") == -1)
            settings.Set("Database.DateOfLastCheck", new DateTime(0, DateTimeKind.Utc).Ticks.ToString(CultureInfo.InvariantCulture));

        #endregion

        #region Screenshot Settings

        if (!settings.Contains("Screenshots.?"))
            settings.Set<string?>("Screenshots.*", null);

        int aspectRatio = settings.GetInt32("Screenshots.AspectRatio");

        if (!settings.Contains("Screenshots.AspectRatio") || aspectRatio < 0 || aspectRatio > 3)
            settings.Set("Screenshots.AspectRatio", 0);

        int colorBlindness = settings.GetInt32("Screenshots.ColorBlindness");

        if (!settings.Contains("Screenshots.ColorBlindness") || colorBlindness < 0 || colorBlindness > 4)
            settings.Set("Screenshots.ColorBlindness", 0);

        string? blacklistIsWhitelist = settings.GetString("Screenshots.BlacklistIsWhitelist");

        if (!settings.Contains("Screenshots.BlacklistIsWhitelist") || (blacklistIsWhitelist != TRUE && blacklistIsWhitelist != FALSE))
            settings.Set("Screenshots.BlacklistIsWhitelist", false); // 1 for always check, 0 for never check

        #endregion

        #region Update Settings

        if (!settings.Contains("Update.?"))
            settings.Set<string?>("Update.*", null);

        string? checkUpd = settings.GetString("Update.Check");

        if (!settings.Contains("Update.Check") || (checkUpd != TRUE && checkUpd != FALSE))
            settings.Set("Update.Check", 1); // 1 for always check, 0 for never check

        #endregion

    }

    public static void PrepareApplicationSettings(ISettingsService settings)
    {
        switch (settings)
        {
            case null:
                throw new ArgumentNullException(nameof(settings), "Settings service cannot be null.");

            case IniSettingsService { IsIniParsed: false } ini:
                ini.Load().Parse();

                break;
        }

        PrepareApplicationSettingsInternally(settings);

        settings.Save();
    }

    private static async Task PrepareApplicationSettingsAsync(ISettingsService settings)
    {
        if (settings is IniSettingsService { IsIniParsed: false } ini)
            ini.Load().Parse();

        PrepareApplicationSettingsInternally(settings);

        await settings.SaveAsync().ConfigureAwait(false);
    }

    private static async Task<DatabaseFetchResult> DownloadSqliteDatabase_CheckPeriodicallyAsync(
        string? dbSourceOverride,
        string? doluSourceOverride,
        bool cacheExists,
        long dateOfLastCheck,
        long tickDifference
    )
    {
        ISettingsService settings = ApplicationServices.Get<ISettingsService>();
        IFullCachingService cache = ApplicationServices.Get<IFullCachingService>();

        try
        {
            string doluSource = doluSourceOverride ?? DB_DOLU_URL;
            string doluString = (await DatabaseFetcher.FetchStringAsync(doluSource, CancellationToken.None).ConfigureAwait(false)).Trim();
            long dateOfLastDatabaseUpdate = Int64.Parse(doluString, CultureInfo.InvariantCulture);

            if ((dateOfLastDatabaseUpdate - dateOfLastCheck) < tickDifference && cacheExists)
                throw new DummyException("Use cached database instead");

            string dbSource = dbSourceOverride ?? DB_URL;
            byte[] databaseBytes = await DatabaseFetcher.FetchBytesAsync(dbSource, CancellationToken.None).ConfigureAwait(false);
            await cache.SetAsync(CACHED_DB_ENTRYNAME, databaseBytes, CacheTarget.Persistent).ConfigureAwait(false);
            settings.Set("Database.DateOfLastCheck", DateTime.UtcNow.Ticks);

            await settings.SaveAsync().ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is HttpRequestException or OverflowException or FormatException or DummyException)
        {
            settings.Set("Database.DateOfLastCheck", DateTime.UtcNow.Ticks);

            await settings.SaveAsync().ConfigureAwait(false);

            if (await cache.GetBytesAsync(CACHED_DB_ENTRYNAME).ConfigureAwait(false) is null)
                return DatabaseFetchResult.CheckErrorNoCache; // critical error
        }

        return DatabaseFetchResult.CheckAndCache;
    }

    public static async Task<DatabaseFetchResult> DownloadSqliteDatabaseAsync(string? dbSourceOverride = null, string? doluSourceOverride = null)
    {
        ISettingsService settings = ApplicationServices.Get<ISettingsService>();
        IFullCachingService cache = ApplicationServices.Get<IFullCachingService>();

        long dateOfLastCheck = settings.GetInt64("Database.DateOfLastCheck");
        bool databaseCacheExists = cache.Exists(CACHED_DB_ENTRYNAME);

        // at least 1 tick of difference
        return await DownloadSqliteDatabase_CheckPeriodicallyAsync(
                       dbSourceOverride,
                       doluSourceOverride,
                       databaseCacheExists,
                       dateOfLastCheck,
                       1
                   )
                   .ConfigureAwait(false);
    }

    /// <summary>
    /// DoomMapGuessr entry point.
    /// </summary>
    /// <param name="args">Commandline arguments</param>
    /// <remarks>
    /// Initialization code. Don't use any Avalonia, third-party APIs or any
    /// SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    /// yet and stuff might break.
    /// </remarks>
    [STAThread]
    public static async Task<int> Main(string[] args)
    {
        // DoomMapGuessr [DbZeroSource] [DoluZeroSource]
        await PrepareRequirementsAsync(args).ConfigureAwait(false);

        BuildAvaloniaApp()
            #if DEBUG
            .WithDeveloperTools()
            #endif
            .StartWithClassicDesktopLifetime(args);

        return 0;
    }

    private static void PrepareDependencyInjection(string[] args)
    {
        Host = CreateHostBuilder(args).Build();
        Host.Start();
        ApplicationServices.Root = Host.Services;
    }

    private static async Task PrepareDependencyInjectionAsync(string[] args)
    {
        Host = CreateHostBuilder(args).Build();
        await Host.StartAsync().ConfigureAwait(false);
        ApplicationServices.Root = Host.Services;
    }

    public static void PrepareRequirements(string[] args)
    {
        // Host and DI
        PrepareDependencyInjection(args);
        ApplicationServices.VersionInfo = new ApplicationVersioningInformation(Assembly.GetExecutingAssembly());

        PrepareApplicationSettings(ApplicationServices.Get<ISettingsService>());

        // Fetch latest release
        if (ApplicationServices.Get<ISettingsService>().GetBoolean("Update.Check"))
            ApplicationServices.SavedRelease = ReleaseFetcher.FetchLatest("mf366-dev", "DoomMapGuessr");
    }

    public static async Task PrepareRequirementsAsync(string[] args)
    {
        // Host and DI
        await PrepareDependencyInjectionAsync(args).ConfigureAwait(false);
        ApplicationServices.VersionInfo = new ApplicationVersioningInformation(Assembly.GetExecutingAssembly());

        await PrepareApplicationSettingsAsync(ApplicationServices.Get<ISettingsService>()).ConfigureAwait(false);

        // Fetch latest release
        if (ApplicationServices.Get<ISettingsService>().GetBoolean("Update.Check"))
            ApplicationServices.SavedRelease = await ReleaseFetcher.FetchLatestAsync("mf366-dev", "DoomMapGuessr").ConfigureAwait(false);
    }
}
#pragma warning restore CA1515
