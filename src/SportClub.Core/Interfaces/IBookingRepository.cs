using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IBookingRepository : IRepository<Booking>
{
    int CountActive(int trainingSessionId);
    bool HasActiveBooking(int trainingSessionId, int memberId);
    IReadOnlyList<Booking> GetActiveForSession(int trainingSessionId);
    IReadOnlyList<Booking> GetForMember(int memberId);
    void Update(Booking booking);
}