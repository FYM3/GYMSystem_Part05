using GYMSystem_Part05.Entites;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default);

        Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
