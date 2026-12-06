using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.TraineerViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Services.Classes
{
    public class TraineerService : ITraineerService
    {
        private readonly ITrainerRepository _trainerRepository;

        public TraineerService(ITrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }
        public async Task<bool> CreateTrainerAsync(CreateTraineerViewModel model, CancellationToken ct = default)
        {
            var trainer = new Traineer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateBirth = model.DateBirth,
                Gender = model.Gender!.Value,
                Specialties = model.Specialties!.Value,
                HireDate = DateTime.UtcNow,
                Address = new Address
                {
                    BuldingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            try
            {
                await _trainerRepository.AddTrainerAsync(trainer, ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerByIdAsync(trainerId, ct);
            if (trainer is null) return false;
            if (await _trainerRepository.HasSessionsAsync(trainerId, ct)) return false;

            try
            {
                await _trainerRepository.DeleteTrainerAsync(trainer, ct);
                return true;
            }
            catch (DbUpdateException)
            {
                return false;
            }
        }

        public async Task<IEnumerable<TraineerViewModel>> GetAllTrainerAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllTrainerAsync(ct);

            return trainers.Select(t => new TraineerViewModel
            {
                Name = t.Name,
                Address = $"{t.Address.BuldingNumber} - {t.Address.Street} - {t.Address.City}",
                Email = t.Email,
                Phone = t.Phone,
                Id = t.Id,
                Specialties = t.Specialties.ToString()
            });
        }

        public async Task<TraineerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetTrainerByIdAsync(trainerId,ct);
            if(trainers == null) return null;
            var trainerViewModel = new TraineerDetailsViewModel()
            {
                Id = trainers.Id,
                Name = trainers.Name,
                Address = $"{trainers.Address.BuldingNumber} - {trainers.Address.Street} - {trainers.Address.City}",
                Phone = trainers.Phone,
                Email = trainers.Email,
                Specialties= trainers.Specialties.ToString(),
                DateBirth = trainers.DateBirth.ToShortDateString(),
                HireDate = trainers.HireDate.ToShortDateString(),
                Gender = trainers.Gender.ToString()  
            };
            return trainerViewModel;
        }


    }
}
