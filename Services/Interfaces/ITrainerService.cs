using GYMSystem_Part05.ViewModels.Trainers;

namespace GYMSystem_Part05.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
    }
}
