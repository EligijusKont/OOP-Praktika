using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class VisitService
{
    private readonly IVisitRepository _visits;
    private readonly IMembershipRepository _memberships;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public VisitService(IVisitRepository visits, IMembershipRepository memberships,
        IUnitOfWork unitOfWork, IClock clock)
    {
        _visits = visits;
        _memberships = memberships;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public Visit CheckIn(int memberId, Manager manager)
    {
        var membership = _memberships.GetLatestForMember(memberId)
                         ?? throw new BusinessRuleException("Narys neturi narystės.");
        if (_visits.ExistsOn(membership.Id, _clock.Today))
            throw new BusinessRuleException("Šiandien apsilankymas jau pažymėtas.");

        membership.RegisterVisit(_clock.Today);
        var visit = new Visit(membership.Id, _clock.Now, manager.Id);

        _unitOfWork.Execute(() =>
        {
            _visits.Add(visit);
            _memberships.Update(membership);
        });
        return visit;
    }

    public IReadOnlyList<Visit> GetForMember(int memberId) => _visits.GetForMember(memberId);
}