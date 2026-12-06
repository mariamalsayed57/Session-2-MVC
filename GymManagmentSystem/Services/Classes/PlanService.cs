using GymManagmentSystem.Interfaces;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.ViewModels.PlanViewModels;

namespace GymManagmentSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository,IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepository.GetAllAsync();
            var planViewModel = Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            });
            return planViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan == null)
            {
                return null; 
            }
            if (!plan.IsActive)
            {
                return null;
            }


            var hasActiceMemberShip = await HasActiveMemberShipAsync(planId, ct);

            if (hasActiceMemberShip)
            {
                return null;
            }

            var PlanViewModel = new UpdatePlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return PlanViewModel;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatePlan, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan == null || !plan.IsActive)
            {
                return false;
            }

            var hasActiveMembership = await HasActiveMemberShipAsync(id, ct);
            if (hasActiveMembership)
            {
                return false;
            }

            plan.Price = updatePlan.Price;
            plan.Description = updatePlan.Description;
            plan.DurationDays = updatePlan.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            //Update Plan

            return await _planRepository.UpdatedAsync(ct) > 0;
        }

        public async Task<bool> ToggleStatusAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null) return false;

            // Active + Active MemberShip XXXXXXX
            // Active + Has  No MemberShip => InActive
            // InActive => Active

            if(plan.IsActive && await HasActiveMemberShipAsync(planId , ct)) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepository.UpdatedAsync(ct) > 0;
        }

        #region HelperMethod


        private Task<bool> HasActiveMemberShipAsync(int id, CancellationToken ct)
        {
            return _membershipRepository.AnyAsync(m => m.PlanID == id && m.EndDate > DateTime.UtcNow, ct);
        }

        #endregion
    }
}
