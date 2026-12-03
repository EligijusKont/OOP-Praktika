using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteTrainingSessionRepository : SqliteRepository<TrainingSession>, ITrainingSessionRepository
{
    public SqliteTrainingSessionRepository(SqliteSession session) : base(session)
    {
    }

    public TrainingSession? GetById(int id) =>
        QuerySingle("SELECT * FROM TrainingSessions WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<TrainingSession> GetAll() => Query("SELECT * FROM TrainingSessions ORDER BY StartsAt DESC;");

    public IReadOnlyList<TrainingSession> GetUpcoming(DateTime from) =>
        Query("SELECT * FROM TrainingSessions WHERE StartsAt >= @from AND IsCancelled = 0 ORDER BY StartsAt;",
            ("@from", from));

    public int Add(TrainingSession session) =>
        Insert(session, """
                        INSERT INTO TrainingSessions (Title, TrainerId, StartsAt, DurationMinutes, Capacity, IsCancelled)
                        VALUES (@title, @trainer, @starts, @duration, @capacity, @cancelled);
                        """,
            ("@title", session.Title), ("@trainer", session.TrainerId), ("@starts", session.StartsAt),
            ("@duration", session.DurationMinutes), ("@capacity", session.Capacity),
            ("@cancelled", session.IsCancelled));

    public void Update(TrainingSession session) =>
        Execute("UPDATE TrainingSessions SET IsCancelled = @cancelled WHERE Id = @id;",
            ("@cancelled", session.IsCancelled), ("@id", session.Id));

    protected override TrainingSession Map(SqliteDataReader reader)
    {
        var session = new TrainingSession(
            reader.ReadText("Title"),
            reader.ReadInt("TrainerId"),
            reader.ReadDateTime("StartsAt"),
            reader.ReadInt("DurationMinutes"),
            reader.ReadInt("Capacity"));
        session.AssignId(reader.ReadInt("Id"));
        if (reader.ReadBool("IsCancelled"))
            session.Cancel();
        return session;
    }
}
