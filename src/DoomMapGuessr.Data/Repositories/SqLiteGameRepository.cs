using System;
using System.Threading.Tasks;

using DoomMapGuessr.Data.Connection;

using Microsoft.Data.Sqlite;


namespace DoomMapGuessr.Data.Repositories;

public class SqLiteGameRepository : IDisposable, IAsyncDisposable
{
    SqliteConnection conn;

    public SqLiteGameRepository(SqLiteConnectionFactory connectionFactory)
    {
        ArgumentNullException.ThrowIfNull(connectionFactory);
        conn = connectionFactory.CreateConnection();
    }

    public async Task GetGamesAsync()
    {
        await conn.OpenAsync().ConfigureAwait(false);
        var command = conn.CreateCommand();
        command.CommandText =
            @""; // todo
    }

    // todo: dispose pattern

    /// <inheritdoc />
    public void Dispose() => conn.Dispose();

    /// <inheritdoc />
    public async ValueTask DisposeAsync() => await conn.DisposeAsync();
}
