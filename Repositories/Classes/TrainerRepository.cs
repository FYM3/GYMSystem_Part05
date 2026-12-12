using GYMSystem_Part05.Context;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GYMSystem_Part05.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDBContext gymDBContext;

        public TrainerRepository(GymDBContext gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDBContext.Trainers.AsNoTracking().ToListAsync(ct);
        }
    }
}
