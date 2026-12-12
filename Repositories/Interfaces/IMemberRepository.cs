using GYMSystem_Part05.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> AddAsync(Member member, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(Member member, CancellationToken ct = default);

        Task<bool> CheckEmailPhoneAsyncAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);

        Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> expression, CancellationToken ct = default);


    }
}
