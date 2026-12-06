using GymManagmentSystem.Entities;

namespace GymManagmentSystem.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Traineer>> GetAllTrainerAsync(CancellationToken ct = default);
        Task<Traineer?> GetTrainerByIdAsync(int Id, CancellationToken ct = default);
        Task<Traineer> AddTrainerAsync(Traineer trainer, CancellationToken ct = default);
        Task DeleteTrainerAsync(Traineer trainer, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);

    }
}
