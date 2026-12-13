using MVC_Gym.ViewModels.Plans;

namespace MVC_Gym.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<IEnumerable<PlanViewmodel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatedViewmodel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatedViewmodel updatedPlan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}