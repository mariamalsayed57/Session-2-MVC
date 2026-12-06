using GymManagmentSystem.ViewModels.PlanViewModels;

namespace GymManagmentSystem.Interfaces
{
    public interface IPlanService
    {
        // Get All Plan
        Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default);

        // Get Plan To Update
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int  planId, CancellationToken ct = default);

        //Update Plan
        Task<bool> UpdatePlanAsync(int id,UpdatePlanViewModel updatePlan, CancellationToken ct = default);

        // Toggle Status
        Task<bool> ToggleStatusAsync(int planId , CancellationToken ct = default);
    }
}
