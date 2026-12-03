using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteSuspensionRepository : SqliteRepository<Suspension>, ISuspensionRepository
{
    public SqliteSuspensionRepository(SqliteSession session) : base(session)
    {
    }

    public Suspension? GetById(int id) => QuerySingle("SELECT * FROM Suspensions WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<Suspension> GetAll() => Query("SELECT * FROM Suspensions ORDER BY RequestedAt DESC;");

    public IReadOnlyList<Suspension> GetPending() =>
        Query("SELECT * FROM Suspensions WHERE Status = 'Pending' ORDER BY RequestedAt;");

    public IReadOnlyList<Suspension> GetForMembership(int membershipId) =>
        Query("SELECT * FROM Suspensions WHERE MembershipId = @membership ORDER BY StartDate;",
            ("@membership", membershipId));

    public int Add(Suspension suspension) =>
        Insert(suspension, """
                           INSERT INTO Suspensions (MembershipId, StartDate, Days, Reason, RequestedAt, Status, DecidedByManagerId)
                           VALUES (@membership, @start, @days, @reason, @requested, @status, @manager);
                           """,
            ("@membership", suspension.MembershipId), ("@start", suspension.StartDate), ("@days", suspension.Days),
            ("@reason", suspension.Reason), ("@requested", suspension.RequestedAt),
            ("@status", suspension.Status), ("@manager", suspension.DecidedByManagerId));

    public void Update(Suspension suspension) =>
        Execute("UPDATE Suspensions SET Status = @status, DecidedByManagerId = @manager WHERE Id = @id;",
            ("@status", suspension.Status), ("@manager", suspension.DecidedByManagerId), ("@id", suspension.Id));

    protected override Suspension Map(SqliteDataReader reader)
    {
        var suspension = new Suspension(
            reader.ReadInt("MembershipId"),
            reader.ReadDate("StartDate"),
            reader.ReadInt("Days"),
            reader.ReadTextOrNull("Reason"),
            reader.ReadDateTime("RequestedAt"),
            reader.ReadEnum<SuspensionStatus>("Status"),
            reader.ReadIntOrNull("DecidedByManagerId"));
        suspension.AssignId(reader.ReadInt("Id"));
        return suspension;
    }
}
