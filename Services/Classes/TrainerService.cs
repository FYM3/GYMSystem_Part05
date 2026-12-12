using AutoMapper;
using GYMSystem_Part05.Repositories.Interfaces;
using GYMSystem_Part05.Services.Interfaces;
using GYMSystem_Part05.ViewModels.Member;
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
    }
}
