using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;


namespace DoomMapGuessr.Helpers;

/// <summary>
/// Helper class for fetching the DoomMapGuessr official database, as well the DOLU file.
/// </summary>
internal static class DatabaseFetcher
{
    private static readonly HttpClient client = new();

    /// <summary>
    /// Fetches the database.
    /// </summary>
    /// <param name="uri">The database URI</param>
    /// <param name="token">The <see cref="CancellationToken" /></param>
    /// <returns>Information containing status code and data regarding the database</returns>
    /// <exception cref="InvalidOperationException"></exception>
    /// <exception cref="HttpRequestException"></exception>
    /// <exception cref="UriFormatException"></exception>
    /// <exception cref="OperationCanceledException"></exception>
    public static async Task<HttpResponseMessage> FetchAsync(
        Uri uri,
        CancellationToken token
    ) =>
        await client.GetAsync(uri, HttpCompletionOption.ResponseContentRead, token).ConfigureAwait(false);

    /// <summary>
    /// Fetches the database as a <see cref="Stream" />.
    /// </summary>
    /// <param name="uri">The database URI</param>
    /// <param name="token">The <see cref="CancellationToken" /></param>
    /// <returns>The database</returns>
    /// <exception cref="OperationCanceledException"></exception>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="HttpRequestException"></exception>
    /// <exception cref="UriFormatException"></exception>
    public static async Task<Stream> FetchStreamAsync(
        Uri uri,
        CancellationToken token
    ) =>
        await client.GetStreamAsync(uri, token).ConfigureAwait(false);

    /// <summary>
    /// Fetches the database as a bytearray.
    /// </summary>
    /// <param name="uri">The database URI</param>
    /// <param name="token">The <see cref="CancellationToken" /></param>
    /// <returns>The database</returns>
    public static async Task<byte[]> FetchBytesAsync(
        Uri uri,
        CancellationToken token
    ) =>
        await client.GetByteArrayAsync(uri, token).ConfigureAwait(false);

    /// <summary>
    /// Fetches the database as a string.
    /// </summary>
    /// <param name="uri">The database URI</param>
    /// <param name="token">The <see cref="CancellationToken" /></param>
    /// <returns>The database</returns>
    public static async Task<string> FetchStringAsync(
        Uri uri,
        CancellationToken token
    ) =>
        await client.GetStringAsync(uri, token).ConfigureAwait(false);
}
