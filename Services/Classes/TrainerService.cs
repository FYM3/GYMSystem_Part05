using AutoMapper;
using GYMSystem_Part05.Entites;
using GYMSystem_Part05.Repositories.Classes;
using GYMSystem_Part05.Repositories.Interfaces;
using GYMSystem_Part05.Services.Interfaces;
using GYMSystem_Part05.ViewModels.Trainers;

namespace GYMSystem_Part05.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository trainerRepository;
        private readonly IMemberShipRepository memberShipRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMemberShipRepository memberShipRepository, IMapper mapper)
        {
            this.trainerRepository = trainerRepository;
            this.memberShipRepository = memberShipRepository;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await trainerRepository.GetAllAsync(ct);

            var TrainerVM = _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);

            return TrainerVM;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await trainerRepository.GetByIdAsync(id, ct);

            if (trainer == null)
                return null;

            var trainerDetailsVM = _mapper.Map<TrainerDetailsViewModel>(trainer);

            return trainerDetailsVM;
        }

        public async Task<bool> AddTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await trainerRepository.CheckEmailPhoneAsyncAsync(t => t.Email == model.Email && t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);

            return await trainerRepository.AddAsync(trainer, ct) > 0;
        }

    }
}
