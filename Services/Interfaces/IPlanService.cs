using GymSystem.ViewModels.Plan;

namespace GymSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel> GetPlanToUpdateAsync(int id,CancellationToken ct = default);
        Task<bool> UpdatedPlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
