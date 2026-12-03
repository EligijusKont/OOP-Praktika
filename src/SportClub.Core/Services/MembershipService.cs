using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class MembershipService
{
    private readonly IMembershipRepository _memberships;
    private readonly IMembershipPlanRepository _plans;
    private readonly IPaymentRepository _payments;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public MembershipService(IMembershipRepository memberships, IMembershipPlanRepository plans,
        IPaymentRepository payments, IUnitOfWork unitOfWork, IClock clock)
    {
        _memberships = memberships;
        _plans = plans;
        _payments = payments;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public Membership Buy(Member member, int planId, PaymentMethod method, Manager? receivedBy)
    {
        var current = _memberships.GetLatestForMember(member.Id);
        if (current is not null && current.IsOngoingOn(_clock.Today))
            throw new BusinessRuleException("Narys jau turi galiojančią narystę – ją galima pratęsti.");

        var plan = _plans.GetById(planId) ?? throw new NotFoundException("Planas nerastas.");
        var membership = MembershipFactory.Create(plan, member.Id, _clock.Today);

        _unitOfWork.Execute(() =>
        {
            _memberships.Add(membership);
            _payments.Add(new Payment(membership.Id, plan.PriceCents, _clock.Now, method, receivedBy?.Id));
        });
        return membership;
    }

    public void Extend(Member member, PaymentMethod method, Manager? receivedBy)
    {
        var membership = _memberships.GetLatestForMember(member.Id)
                         ?? throw new BusinessRuleException("Narys neturi narystės, kurią būtų galima pratęsti.");
        var plan = _plans.GetById(membership.PlanId) ?? throw new NotFoundException("Planas nerastas.");

        membership.Extend(plan, _clock.Today);

        _unitOfWork.Execute(() =>
        {
            _memberships.Update(membership);
            _payments.Add(new Payment(membership.Id, plan.PriceCents, _clock.Now, method, receivedBy?.Id));
        });
    }

    public Membership? GetCurrent(int memberId) => _memberships.GetLatestForMember(memberId);

    public Membership GetById(int membershipId) =>
        _memberships.GetById(membershipId) ?? throw new NotFoundException("Narystė nerasta.");

    public IReadOnlyList<Membership> GetHistory(int memberId) => _memberships.GetForMember(memberId);

    public IReadOnlyList<Payment> GetPayments(int memberId) => _payments.GetForMember(memberId);

    public IReadOnlyList<Membership> GetExpiringSoon(int days)
    {
        var today = _clock.Today;
        return _memberships.GetExpiringBetween(today, today.AddDays(days))
            .Where(m => m.IsOngoingOn(today))
            .ToList();
    }
}