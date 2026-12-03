using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteBookingRepository : SqliteRepository<Booking>, IBookingRepository
{
    public SqliteBookingRepository(SqliteSession session) : base(session)
    {
    }

    public Booking? GetById(int id) => QuerySingle("SELECT * FROM Bookings WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<Booking> GetAll() => Query("SELECT * FROM Bookings ORDER BY BookedAt DESC;");

    public int CountActive(int trainingSessionId) =>
        Count("SELECT COUNT(*) FROM Bookings WHERE TrainingSessionId = @session AND IsCancelled = 0;",
            ("@session", trainingSessionId));

    public bool HasActiveBooking(int trainingSessionId, int memberId) =>
        Count("""
              SELECT COUNT(*) FROM Bookings
              WHERE TrainingSessionId = @session AND MemberId = @member AND IsCancelled = 0;
              """, ("@session", trainingSessionId), ("@member", memberId)) > 0;

    public IReadOnlyList<Booking> GetActiveForSession(int trainingSessionId) =>
        Query("SELECT * FROM Bookings WHERE TrainingSessionId = @session AND IsCancelled = 0 ORDER BY BookedAt;",
            ("@session", trainingSessionId));

    public IReadOnlyList<Booking> GetForMember(int memberId) =>
        Query("SELECT * FROM Bookings WHERE MemberId = @member ORDER BY BookedAt DESC;", ("@member", memberId));

    public int Add(Booking booking) =>
        Insert(booking, """
                        INSERT INTO Bookings (TrainingSessionId, MemberId, BookedAt, IsCancelled)
                        VALUES (@session, @member, @booked, @cancelled);
                        """,
            ("@session", booking.TrainingSessionId), ("@member", booking.MemberId),
            ("@booked", booking.BookedAt), ("@cancelled", booking.IsCancelled));

    public void Update(Booking booking) =>
        Execute("UPDATE Bookings SET IsCancelled = @cancelled WHERE Id = @id;",
            ("@cancelled", booking.IsCancelled), ("@id", booking.Id));

    protected override Booking Map(SqliteDataReader reader)
    {
        var booking = new Booking(
            reader.ReadInt("TrainingSessionId"),
            reader.ReadInt("MemberId"),
            reader.ReadDateTime("BookedAt"));
        booking.AssignId(reader.ReadInt("Id"));
        if (reader.ReadBool("IsCancelled"))
            booking.Cancel();
        return booking;
    }
}
