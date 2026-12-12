using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Repositories.Classes
{
    public class TraineerRepository : GenericRepository<Traineer>, ITrainerRepository
    {

        public TraineerRepository(GymdbContext gymdbContext):base(gymdbContext)
        {
           
        }

        public async Task<Traineer?> GetTrainerByIdAsync(int Id, CancellationToken ct = default)
         => await _gymdbContext.Traineers.FirstOrDefaultAsync(t => t.Id == Id, ct);

        public async Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default)
         => await _gymdbContext.Sessions.AnyAsync(s => s.Id == trainerId, ct);

    }
}
