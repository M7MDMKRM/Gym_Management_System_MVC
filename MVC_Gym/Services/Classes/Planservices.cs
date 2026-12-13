using MVC_Gym.Repositories.Entites;
using MVC_Gym.Repositories.Interfaces;
using MVC_Gym.Services.Interfaces;
using MVC_Gym.ViewModels.Plans;

namespace MVC_Gym.Services.Classes
{
    public class Planservices : IPlanServices
    {
        private readonly IPlanRepositorie _planRepo;
        private readonly IMembershipRepositories _membershipRepo;

        public Planservices(IPlanRepositorie planRepo,
            IMembershipRepositories membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }

        public async Task<IEnumerable<PlanViewmodel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(ct: ct);
            var plansViewModel = plans.Select(P => new PlanViewmodel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return plansViewModel;
        }

        public async Task<UpdatedViewmodel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return null;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(
                M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
                return null;

            var viewModel = new UpdatedViewmodel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return viewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
                return false;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(
                M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships && plan.IsActive)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await _planRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatedViewmodel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
                return false;

            var hasCurrentMemberships = await _membershipRepo.AnyAsync(
                M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (hasCurrentMemberships)
                return false;

            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.Price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}