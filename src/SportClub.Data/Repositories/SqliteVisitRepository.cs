using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteVisitRepository : SqliteRepository<Visit>, IVisitRepository
{
    public SqliteVisitRepository(SqliteSession session) : base(session)
    {
    }

    public Visit? GetById(int id) => QuerySingle("SELECT * FROM Visits WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<Visit> GetAll() => Query("SELECT * FROM Visits ORDER BY VisitedAt DESC;");

    public bool ExistsOn(int membershipId, DateOnly date) =>
        Count("SELECT COUNT(*) FROM Visits WHERE MembershipId = @membership AND date(VisitedAt) = @date;",
            ("@membership", membershipId), ("@date", date)) > 0;

    public IReadOnlyList<Visit> GetForMember(int memberId) =>
        Query("""
              SELECT v.* FROM Visits v
              JOIN Memberships m ON m.Id = v.MembershipId
              WHERE m.MemberId = @member
              ORDER BY v.VisitedAt DESC;
              """, ("@member", memberId));

    public int Add(Visit visit) =>
        Insert(visit, """
                      INSERT INTO Visits (MembershipId, VisitedAt, CheckedInByManagerId)
                      VALUES (@membership, @visited, @manager);
                      """,
            ("@membership", visit.MembershipId), ("@visited", visit.VisitedAt),
            ("@manager", visit.CheckedInByManagerId));

    protected override Visit Map(SqliteDataReader reader)
    {
        var visit = new Visit(
            reader.ReadInt("MembershipId"),
            reader.ReadDateTime("VisitedAt"),
            reader.ReadInt("CheckedInByManagerId"));
        visit.AssignId(reader.ReadInt("Id"));
        return visit;
    }
}
