using System.IO;
using Microsoft.Data.Sqlite;

namespace MikroIDE.Services;

public sealed class LocalDatabase : IAsyncDisposable
{
    private readonly string _dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MikroIDE", "mikroide.db");
    private string ConnectionString => new SqliteConnectionStringBuilder { DataSource = _dbPath }.ToString();

    public async Task InitializeAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_dbPath)!);
        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS RecentProjects (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Path TEXT NOT NULL UNIQUE,
                LastOpenedUtc TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS LocalMetadata (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
    }

    public async Task AddRecentProjectAsync(string path)
    {
        await using var connection = new SqliteConnection(ConnectionString);
        await connection.OpenAsync();
        var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO RecentProjects(Path, LastOpenedUtc) VALUES($path, $time) ON CONFLICT(Path) DO UPDATE SET LastOpenedUtc = excluded.LastOpenedUtc;";
        command.Parameters.AddWithValue("$path", path);
        command.Parameters.AddWithValue("$time", DateTime.UtcNow.ToString("O"));
        await command.ExecuteNonQueryAsync();
    }

    public async ValueTask DisposeAsync() => await Task.CompletedTask;
}
