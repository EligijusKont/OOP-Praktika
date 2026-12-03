using SportClub.Core.Interfaces;

namespace SportClub.Data;

public class SqliteUnitOfWork : IUnitOfWork
{
    private readonly SqliteSession _session;

    public SqliteUnitOfWork(SqliteSession session)
    {
        _session = session;
    }

    public void Execute(Action work)
    {
        if (_session.Transaction is not null)
        {
            work();
            return;
        }

        using var transaction = _session.Connection.BeginTransaction();
        _session.Transaction = transaction;
        try
        {
            work();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
        finally
        {
            _session.Transaction = null;
        }
    }
}
