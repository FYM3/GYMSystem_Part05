using GYMSystem_Part05.Context;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Classes
{
    public class MemberShipRepository : IMemberShipRepository
    {
        private readonly GymDBContext context;
        public MemberShipRepository(GymDBContext dBContext)
        {
            this.context = dBContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
            return await context.MemberShips.AnyAsync(expression, ct);
        }
    }
}
