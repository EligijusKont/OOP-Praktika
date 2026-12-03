using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;

namespace SportClub.Data.Repositories;

public abstract class SqliteRepository<T> where T : Entity
{
    protected SqliteSession Session { get; }

    protected SqliteRepository(SqliteSession session)
    {
        Session = session;
    }

    protected abstract T Map(SqliteDataReader reader);

    protected IReadOnlyList<T> Query(string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = Session.CreateCommand(sql, parameters);
        using var reader = command.ExecuteReader();
        var result = new List<T>();
        while (reader.Read())
            result.Add(Map(reader));
        return result;
    }

    protected T? QuerySingle(string sql, params (string Name, object? Value)[] parameters) =>
        Query(sql, parameters).FirstOrDefault();

    protected int Insert(T entity, string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = Session.CreateCommand(sql + " SELECT last_insert_rowid();", parameters);
        var id = Convert.ToInt32(command.ExecuteScalar());
        entity.AssignId(id);
        return id;
    }

    protected void Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = Session.CreateCommand(sql, parameters);
        command.ExecuteNonQuery();
    }

    protected int Count(string sql, params (string Name, object? Value)[] parameters)
    {
        using var command = Session.CreateCommand(sql, parameters);
        return Convert.ToInt32(command.ExecuteScalar());
    }
}
