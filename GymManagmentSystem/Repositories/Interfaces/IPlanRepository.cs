using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
        Task<Plan?> GetPlanByIdAsync(int Id , CancellationToken ct = default);
    }
}
