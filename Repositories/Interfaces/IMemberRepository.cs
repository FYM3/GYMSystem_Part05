using GYMSystem_Part05.Entites;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

        Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);

    }
}
