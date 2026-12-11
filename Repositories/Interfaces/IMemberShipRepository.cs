using GYMSystem_Part05.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface IMemberShipRepository
    {

        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default);


    }
}
