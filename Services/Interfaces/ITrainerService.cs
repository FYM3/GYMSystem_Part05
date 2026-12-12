using GYMSystem_Part05.ViewModels.Trainers;

namespace GYMSystem_Part05.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
    }
}
