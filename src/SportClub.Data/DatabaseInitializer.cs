using SportClub.Core.Domain;
using SportClub.Core.Interfaces;
using SportClub.Data.Repositories;

namespace SportClub.Data;

public class DatabaseInitializer
{
    public const string AdminEmail = "admin@sportclub.lt";
    public const string AdminPassword = "Admin123!";

    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FirstName TEXT NOT NULL,
            LastName TEXT NOT NULL,
            Email TEXT NOT NULL UNIQUE,
            Phone TEXT NULL,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL,
            IsBlocked INTEGER NOT NULL DEFAULT 0,
            CreatedAt TEXT NOT NULL
        );
        CREATE TABLE IF NOT EXISTS MembershipPlans (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Type TEXT NOT NULL,
            PriceCents INTEGER NOT NULL,
            DurationDays INTEGER NOT NULL,
            VisitCount INTEGER NULL,
            IsActive INTEGER NOT NULL DEFAULT 1
        );
        CREATE TABLE IF NOT EXISTS Memberships (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            MemberId INTEGER NOT NULL REFERENCES Users(Id),
            PlanId INTEGER NOT NULL REFERENCES MembershipPlans(Id),
            StartDate TEXT NOT NULL,
            EndDate TEXT NOT NULL,
            VisitsLeft INTEGER NULL
        );
        CREATE TABLE IF NOT EXISTS Payments (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            MembershipId INTEGER NOT NULL REFERENCES Memberships(Id),
            AmountCents INTEGER NOT NULL,
            PaidAt TEXT NOT NULL,
            Method TEXT NOT NULL,
            ReceivedByManagerId INTEGER NULL REFERENCES Users(Id)
        );
        CREATE TABLE IF NOT EXISTS Suspensions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            MembershipId INTEGER NOT NULL REFERENCES Memberships(Id),
            StartDate TEXT NOT NULL,
            Days INTEGER NOT NULL,
            Reason TEXT NULL,
            RequestedAt TEXT NOT NULL,
            Status TEXT NOT NULL DEFAULT 'Pending',
            DecidedByManagerId INTEGER NULL REFERENCES Users(Id)
        );
        CREATE TABLE IF NOT EXISTS Visits (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            MembershipId INTEGER NOT NULL REFERENCES Memberships(Id),
            VisitedAt TEXT NOT NULL,
            CheckedInByManagerId INTEGER NOT NULL REFERENCES Users(Id)
        );
        CREATE TABLE IF NOT EXISTS Trainers (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FirstName TEXT NOT NULL,
            LastName TEXT NOT NULL,
            Specialization TEXT NULL,
            IsActive INTEGER NOT NULL DEFAULT 1
        );
        CREATE TABLE IF NOT EXISTS TrainingSessions (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Title TEXT NOT NULL,
            TrainerId INTEGER NOT NULL REFERENCES Trainers(Id),
            StartsAt TEXT NOT NULL,
            DurationMinutes INTEGER NOT NULL,
            Capacity INTEGER NOT NULL,
            IsCancelled INTEGER NOT NULL DEFAULT 0
        );
        CREATE TABLE IF NOT EXISTS Bookings (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            TrainingSessionId INTEGER NOT NULL REFERENCES TrainingSessions(Id),
            MemberId INTEGER NOT NULL REFERENCES Users(Id),
            BookedAt TEXT NOT NULL,
            IsCancelled INTEGER NOT NULL DEFAULT 0
        );
        """;

    private readonly SqliteSession _session;
    private readonly IPasswordHasher _hasher;
    private readonly IClock _clock;

    public DatabaseInitializer(SqliteSession session, IPasswordHasher hasher, IClock clock)
    {
        _session = session;
        _hasher = hasher;
        _clock = clock;
    }

    public void EnsureCreated()
    {
        using (var command = _session.CreateCommand(Schema))
            command.ExecuteNonQuery();
        SeedAdmin();
    }

    private void SeedAdmin()
    {
        using var command = _session.CreateCommand("SELECT COUNT(*) FROM Users WHERE Role = 'Admin';");
        if (Convert.ToInt32(command.ExecuteScalar()) > 0)
            return;

        var admin = new Admin("Sistemos", "Administratorius", AdminEmail, null,
            _hasher.Hash(AdminPassword), _clock.Now);
        new SqliteUserRepository(_session).Add(admin);
    }
}
