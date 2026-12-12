using GYMSystem_Part05.Entites;

namespace GYMSystem_Part05.Repositories.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
    }
}
