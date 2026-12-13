using GYMSystem_Part05.Context;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDBContext gymDBContext;

        public TrainerRepository(GymDBContext gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await gymDBContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDBContext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymDBContext.Trainers.FindAsync(id, ct);
        }

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            await gymDBContext.Trainers.AddAsync(trainer, ct);

            return await SaveAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            gymDBContext.Trainers.Remove(trainer);

            return await SaveAsync(ct);
        }

        public async Task<bool> CheckEmailPhoneAsyncAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Trainers.AnyAsync(exp, ct);
        }

        public async Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Trainers.FirstOrDefaultAsync(exp, ct);
        }
    }
}
