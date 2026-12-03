using SportClub.Core.Interfaces;
using SportClub.Core.Services;
using SportClub.Data.Repositories;

namespace SportClub.Data;

public sealed class AppServices : IDisposable
{
    private readonly SqliteSession _session;

    public IClock Clock { get; }
    public AuthService Auth { get; }
    public UserService Users { get; }
    public PlanService Plans { get; }
    public MembershipService Memberships { get; }
    public SuspensionService Suspensions { get; }
    public VisitService Visits { get; }
    public TrainerService Trainers { get; }
    public TrainingService Trainings { get; }
    public StatisticsService Statistics { get; }

    public AppServices(string connectionString, IClock clock)
    {
        Clock = clock;
        _session = new SqliteSession(connectionString);
        var hasher = new Pbkdf2PasswordHasher();
        new DatabaseInitializer(_session, hasher, clock).EnsureCreated();

        var users = new SqliteUserRepository(_session);
        var plans = new SqliteMembershipPlanRepository(_session);
        var memberships = new SqliteMembershipRepository(_session);
        var payments = new SqlitePaymentRepository(_session);
        var suspensions = new SqliteSuspensionRepository(_session);
        var visits = new SqliteVisitRepository(_session);
        var trainers = new SqliteTrainerRepository(_session);
        var sessions = new SqliteTrainingSessionRepository(_session);
        var bookings = new SqliteBookingRepository(_session);
        var statistics = new SqliteStatisticsRepository(_session);
        var unitOfWork = new SqliteUnitOfWork(_session);

        Auth = new AuthService(users, hasher, clock);
        Users = new UserService(users, hasher, clock);
        Plans = new PlanService(plans);
        Memberships = new MembershipService(memberships, plans, payments, unitOfWork, clock);
        Suspensions = new SuspensionService(suspensions, memberships, unitOfWork, clock);
        Visits = new VisitService(visits, memberships, unitOfWork, clock);
        Trainers = new TrainerService(trainers);
        Trainings = new TrainingService(sessions, bookings, memberships, trainers, users, unitOfWork, clock);
        Statistics = new StatisticsService(statistics, payments, clock);
    }

    public void Dispose() => _session.Dispose();
}
