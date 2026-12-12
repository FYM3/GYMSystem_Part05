using GYMSystem_Part05.Context;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDBContext gymDBContext;

        public MemberRepository(GymDBContext gymDBContext)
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

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDBContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymDBContext.Members.FindAsync(id, ct);
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            gymDBContext.Members.Add(member);

            return await SaveAsync(ct);
        }

        public async Task<bool> CheckEmailPhoneAsyncAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Members.AnyAsync(exp, ct);
        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await gymDBContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            gymDBContext.Members.Remove(member);

            return await SaveAsync(ct);
        }
    }
}
