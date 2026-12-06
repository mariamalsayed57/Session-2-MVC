using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class TraineerRepository : ITrainerRepository
    {
        private readonly GymdbContext _gymdbContext;

        public TraineerRepository(GymdbContext gymdbContext)
        {
            _gymdbContext = gymdbContext;
        }
        public async Task<Traineer> AddTrainerAsync(Traineer trainer, CancellationToken ct = default)
        {
            await _gymdbContext.Traineers.AddAsync(trainer, ct);
            await _gymdbContext.SaveChangesAsync(ct);
            return trainer;
        }

        public async Task DeleteTrainerAsync(Traineer trainer, CancellationToken ct = default)
        {
            _gymdbContext.Traineers.Remove(trainer);
            await _gymdbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Traineer>> GetAllTrainerAsync(CancellationToken ct = default)
        => await _gymdbContext.Traineers.AsNoTracking().ToListAsync(ct);

        public async Task<Traineer?> GetTrainerByIdAsync(int Id, CancellationToken ct = default)
         => await _gymdbContext.Traineers.FirstOrDefaultAsync(t => t.Id == Id, ct);

        public async Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
         => await _gymdbContext.Sessions.AnyAsync(s => s.Id == trainerId, ct);
        public async Task<int> UpdateAsync(CancellationToken ct = default)
         => await _gymdbContext.SaveChangesAsync(ct);

    }
}
