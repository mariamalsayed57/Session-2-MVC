using GymManagmentSystem.ViewModels.MemberViewModels;
using GymManagmentSystem.ViewModels.TraineerViewModels;

namespace GymManagmentSystem.Services.Interfaces
{
    public interface ITraineerService
    {
        Task<IEnumerable<TraineerViewModel>> GetAllTrainerAsync(CancellationToken ct = default);
        Task<TraineerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default);
        Task<bool> CreateTrainerAsync(CreateTraineerViewModel model ,CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
        Task<UpdateTraineerViewModel?> GetTrainerForEditAsync(int trainerId, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int trainerId, UpdateTraineerViewModel model, CancellationToken ct = default);
    }
}
