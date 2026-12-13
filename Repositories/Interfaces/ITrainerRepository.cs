using GYMSystem_Part05.Entites;
using System.Linq.Expressions;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsyncAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
    }
}
