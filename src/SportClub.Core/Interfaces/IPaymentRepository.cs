using SportClub.Core.Domain;

namespace SportClub.Core.Interfaces;

public interface IPaymentRepository : IRepository<Payment>
{
    IReadOnlyList<Payment> GetForMember(int memberId);
    int GetTotalBetween(DateTime from, DateTime to);
}