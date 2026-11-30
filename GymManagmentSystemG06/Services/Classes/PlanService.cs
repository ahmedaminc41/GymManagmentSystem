using GymManagmentSystemG06.Entities;
using GymManagmentSystemG06.Repositories.Classes;
using GymManagmentSystemG06.Repositories.Interfaces;
using GymManagmentSystemG06.Services.Interfaces;
using GymManagmentSystemG06.ViewModel.Plan;

namespace GymManagmentSystemG06.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository
            )
        {
            _planRepository=planRepository;
            _membershipRepository=membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            // Mapping 
            var planViewModels = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Description = P.Description,
                Name = P.Name,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive,
                Price = P.Price

            });

            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return null;

            // Membership
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;

            // Mapping  --> Casting
            // Manual Mapping

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };


            return planViewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel editPlan, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive) return false;

            // Membership
            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == planFromDb.Id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;


            planFromDb.Price = editPlan.Price;
            planFromDb.Description = editPlan.Description;
            planFromDb.DurationDays = editPlan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
    
        
    }
}
