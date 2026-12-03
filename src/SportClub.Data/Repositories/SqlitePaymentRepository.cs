using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqlitePaymentRepository : SqliteRepository<Payment>, IPaymentRepository
{
    public SqlitePaymentRepository(SqliteSession session) : base(session)
    {
    }

    public Payment? GetById(int id) => QuerySingle("SELECT * FROM Payments WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<Payment> GetAll() => Query("SELECT * FROM Payments ORDER BY PaidAt DESC;");

    public IReadOnlyList<Payment> GetForMember(int memberId) =>
        Query("""
              SELECT p.* FROM Payments p
              JOIN Memberships m ON m.Id = p.MembershipId
              WHERE m.MemberId = @member
              ORDER BY p.PaidAt DESC;
              """, ("@member", memberId));

    public int GetTotalBetween(DateTime from, DateTime to) =>
        Count("SELECT COALESCE(SUM(AmountCents), 0) FROM Payments WHERE PaidAt >= @from AND PaidAt < @to;",
            ("@from", from), ("@to", to));

    public int Add(Payment payment) =>
        Insert(payment, """
                        INSERT INTO Payments (MembershipId, AmountCents, PaidAt, Method, ReceivedByManagerId)
                        VALUES (@membership, @amount, @paid, @method, @manager);
                        """,
            ("@membership", payment.MembershipId), ("@amount", payment.AmountCents), ("@paid", payment.PaidAt),
            ("@method", payment.Method), ("@manager", payment.ReceivedByManagerId));

    protected override Payment Map(SqliteDataReader reader)
    {
        var payment = new Payment(
            reader.ReadInt("MembershipId"),
            reader.ReadInt("AmountCents"),
            reader.ReadDateTime("PaidAt"),
            reader.ReadEnum<PaymentMethod>("Method"),
            reader.ReadIntOrNull("ReceivedByManagerId"));
        payment.AssignId(reader.ReadInt("Id"));
        return payment;
    }
}
