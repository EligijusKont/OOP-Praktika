using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class TrainingService
{
    private readonly ITrainingSessionRepository _sessions;
    private readonly IBookingRepository _bookings;
    private readonly IMembershipRepository _memberships;
    private readonly ITrainerRepository _trainers;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public TrainingService(ITrainingSessionRepository sessions, IBookingRepository bookings,
        IMembershipRepository memberships, ITrainerRepository trainers, IUserRepository users,
        IUnitOfWork unitOfWork, IClock clock)
    {
        _sessions = sessions;
        _bookings = bookings;
        _memberships = memberships;
        _trainers = trainers;
        _users = users;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public TrainingSession CreateSession(string title, int trainerId, DateTime startsAt, int durationMinutes,
        int capacity)
    {
        var trainer = _trainers.GetById(trainerId) ?? throw new NotFoundException("Treneris nerastas.");
        if (!trainer.IsActive)
            throw new BusinessRuleException("Šis treneris nebedirba.");
        if (startsAt <= _clock.Now)
            throw new ValidationException("Treniruotės laikas turi būti ateityje.");

        var session = new TrainingSession(title, trainerId, startsAt, durationMinutes, capacity);
        _sessions.Add(session);
        return session;
    }

    public void CancelSession(int sessionId)
    {
        var session = GetSession(sessionId);
        if (session.HasStarted(_clock.Now))
            throw new BusinessRuleException("Prasidėjusios treniruotės atšaukti negalima.");

        var bookings = _bookings.GetActiveForSession(sessionId);
        session.Cancel();
        foreach (var booking in bookings)
            booking.Cancel();

        _unitOfWork.Execute(() =>
        {
            _sessions.Update(session);
            foreach (var booking in bookings)
                _bookings.Update(booking);
        });
    }

    public Booking Book(Member member, int sessionId)
    {
        var session = GetSession(sessionId);
        if (session.IsCancelled)
            throw new BusinessRuleException("Treniruotė atšaukta.");
        if (session.HasStarted(_clock.Now))
            throw new BusinessRuleException("Treniruotė jau prasidėjo.");

        var membership = _memberships.GetLatestForMember(member.Id);
        if (membership is null || !membership.IsValidOn(DateOnly.FromDateTime(session.StartsAt)))
            throw new BusinessRuleException("Treniruotės dieną jūsų narystė negalioja.");
        if (_bookings.HasActiveBooking(sessionId, member.Id))
            throw new BusinessRuleException("Jūs jau užsiregistravę į šią treniruotę.");
        if (_bookings.CountActive(sessionId) >= session.Capacity)
            throw new BusinessRuleException("Laisvų vietų nebėra.");

        var booking = new Booking(sessionId, member.Id, _clock.Now);
        _bookings.Add(booking);
        return booking;
    }

    public void CancelBooking(Member member, int bookingId)
    {
        var booking = _bookings.GetById(bookingId);
        if (booking is null || booking.MemberId != member.Id)
            throw new NotFoundException("Registracija nerasta.");
        if (GetSession(booking.TrainingSessionId).HasStarted(_clock.Now))
            throw new BusinessRuleException("Prasidėjusios treniruotės registracijos atšaukti negalima.");

        booking.Cancel();
        _bookings.Update(booking);
    }

    public IReadOnlyList<TrainingSession> GetSchedule() => _sessions.GetUpcoming(_clock.Now);

    public int GetFreeSpots(TrainingSession session) => session.Capacity - _bookings.CountActive(session.Id);

    public IReadOnlyList<Member> GetParticipants(int sessionId) =>
        _bookings.GetActiveForSession(sessionId)
            .Select(b => _users.GetById(b.MemberId))
            .OfType<Member>()
            .ToList();

    public IReadOnlyList<Booking> GetMemberBookings(int memberId) => _bookings.GetForMember(memberId);

    public TrainingSession GetSession(int sessionId) =>
        _sessions.GetById(sessionId) ?? throw new NotFoundException("Treniruotė nerasta.");
}