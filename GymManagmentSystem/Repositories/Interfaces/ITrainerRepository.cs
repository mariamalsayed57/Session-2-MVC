using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Traineer>
    {
        Task<Traineer?> GetTrainerByIdAsync(int Id, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);

    }
}
