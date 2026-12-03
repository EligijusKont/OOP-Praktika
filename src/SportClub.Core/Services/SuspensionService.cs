using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class SuspensionService
{
    private readonly ISuspensionRepository _suspensions;
    private readonly IMembershipRepository _memberships;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public SuspensionService(ISuspensionRepository suspensions, IMembershipRepository memberships,
        IUnitOfWork unitOfWork, IClock clock)
    {
        _suspensions = suspensions;
        _memberships = memberships;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public Suspension Request(Member member, DateOnly startDate, int days, string? reason)
    {
        var membership = _memberships.GetLatestForMember(member.Id);
        if (membership is null || !membership.IsOngoingOn(_clock.Today))
            throw new BusinessRuleException("Neturite galiojančios narystės.");

        var suspension = membership.RequestSuspension(startDate, days, reason, _clock.Now);
        _suspensions.Add(suspension);
        return suspension;
    }

    public void Approve(int suspensionId, Manager manager)
    {
        var membership = GetMembershipOf(suspensionId);
        membership.ApproveSuspension(suspensionId, manager);
        var suspension = membership.Suspensions.First(s => s.Id == suspensionId);

        _unitOfWork.Execute(() =>
        {
            _suspensions.Update(suspension);
            _memberships.Update(membership);
        });
    }

    public void Reject(int suspensionId, Manager manager)
    {
        var membership = GetMembershipOf(suspensionId);
        membership.RejectSuspension(suspensionId, manager);
        _suspensions.Update(membership.Suspensions.First(s => s.Id == suspensionId));
    }

    public IReadOnlyList<Suspension> GetPending() => _suspensions.GetPending();

    private Membership GetMembershipOf(int suspensionId)
    {
        var suspension = _suspensions.GetById(suspensionId)
                         ?? throw new NotFoundException("Sustabdymo prašymas nerastas.");
        return _memberships.GetById(suspension.MembershipId)
               ?? throw new NotFoundException("Narystė nerasta.");
    }
}