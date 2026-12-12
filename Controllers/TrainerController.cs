using GYMSystem_Part05.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem_Part05.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #region Get All Trainers

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var trainers = await trainerService.GetAllTrainersAsync(ct);

            return View(trainers);
        }

        #endregion
    }
}
