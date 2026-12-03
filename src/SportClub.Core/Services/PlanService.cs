using SportClub.Core.Domain;
using SportClub.Core.Exceptions;
using SportClub.Core.Interfaces;

namespace SportClub.Core.Services;

public class PlanService
{
    private readonly IMembershipPlanRepository _plans;

    public PlanService(IMembershipPlanRepository plans)
    {
        _plans = plans;
    }

    public MembershipPlan Create(string name, PlanType type, int priceCents, int durationDays, int? visitCount)
    {
        var plan = new MembershipPlan(name, type, priceCents, durationDays, visitCount);
        _plans.Add(plan);
        return plan;
    }

    public void Update(int planId, string name, int priceCents, int durationDays, int? visitCount)
    {
        var plan = GetById(planId);
        plan.Update(name, priceCents, durationDays, visitCount);
        _plans.Update(plan);
    }

    public void Deactivate(int planId)
    {
        var plan = GetById(planId);
        plan.Deactivate();
        _plans.Update(plan);
    }

    public void Delete(int planId)
    {
        GetById(planId);
        if (_plans.HasMemberships(planId))
            throw new BusinessRuleException("Šis planas jau pirktas – jį galima tik deaktyvuoti.");
        _plans.Delete(planId);
    }

    public MembershipPlan GetById(int planId) =>
        _plans.GetById(planId) ?? throw new NotFoundException("Planas nerastas.");

    public IReadOnlyList<MembershipPlan> GetActive() => _plans.GetActive();

    public IReadOnlyList<MembershipPlan> GetAll() => _plans.GetAll();
}