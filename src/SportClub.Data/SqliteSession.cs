using Microsoft.Data.Sqlite;

namespace SportClub.Data;

public class SqliteSession : IDisposable
{
    public SqliteConnection Connection { get; }
    public SqliteTransaction? Transaction { get; set; }

    public SqliteSession(string connectionString)
    {
        Connection = new SqliteConnection(connectionString);
        Connection.Open();
        using var command = CreateCommand("PRAGMA foreign_keys = ON;");
        command.ExecuteNonQuery();
    }

    public SqliteCommand CreateCommand(string sql, params (string Name, object? Value)[] parameters)
    {
        var command = Connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = Transaction;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, DbValue.ToDb(value));
        return command;
    }

    public void Dispose() => Connection.Dispose();
}
