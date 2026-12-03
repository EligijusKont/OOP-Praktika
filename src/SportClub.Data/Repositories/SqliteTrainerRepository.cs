using Microsoft.Data.Sqlite;
using SportClub.Core.Domain;
using SportClub.Core.Interfaces;

namespace SportClub.Data.Repositories;

public class SqliteTrainerRepository : SqliteRepository<Trainer>, ITrainerRepository
{
    public SqliteTrainerRepository(SqliteSession session) : base(session)
    {
    }

    public Trainer? GetById(int id) => QuerySingle("SELECT * FROM Trainers WHERE Id = @id;", ("@id", id));

    public IReadOnlyList<Trainer> GetAll() => Query("SELECT * FROM Trainers ORDER BY LastName, FirstName;");

    public IReadOnlyList<Trainer> GetActive() =>
        Query("SELECT * FROM Trainers WHERE IsActive = 1 ORDER BY LastName, FirstName;");

    public int Add(Trainer trainer) =>
        Insert(trainer, """
                        INSERT INTO Trainers (FirstName, LastName, Specialization, IsActive)
                        VALUES (@first, @last, @spec, @active);
                        """,
            ("@first", trainer.FirstName), ("@last", trainer.LastName),
            ("@spec", trainer.Specialization), ("@active", trainer.IsActive));

    public void Update(Trainer trainer) =>
        Execute("""
                UPDATE Trainers
                SET FirstName = @first, LastName = @last, Specialization = @spec, IsActive = @active
                WHERE Id = @id;
                """,
            ("@first", trainer.FirstName), ("@last", trainer.LastName), ("@spec", trainer.Specialization),
            ("@active", trainer.IsActive), ("@id", trainer.Id));

    protected override Trainer Map(SqliteDataReader reader)
    {
        var trainer = new Trainer(
            reader.ReadText("FirstName"),
            reader.ReadText("LastName"),
            reader.ReadTextOrNull("Specialization"));
        trainer.AssignId(reader.ReadInt("Id"));
        if (!reader.ReadBool("IsActive"))
            trainer.Deactivate();
        return trainer;
    }
}
