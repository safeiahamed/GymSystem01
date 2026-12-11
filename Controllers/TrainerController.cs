using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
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
            var result = await trainerService.GetAllTrainerAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Trainer Details
        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        #endregion

        #region Create Trainer
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer)
        {
            if (!ModelState.IsValid)
            {
                return View(createTrainer);
            }
            var result=await trainerService.AddAsync(createTrainer);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Add Trainer");
                return View(createTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit Trainer
        [HttpGet]
        public async Task<IActionResult> Edit(int id ,CancellationToken ct = default)
        {
            var trainer=await trainerService.GetTrainerToUpdateAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,TrainerToUpdateViewModel updateTrainer,CancellationToken ct= default)
        {
            if(!ModelState.IsValid)
            {
                return View(updateTrainer);
            }
            var result = await trainerService.UpdateTrainerAsync(id, updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Trainer ");
                return View(updateTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
           
        }
        #endregion

        #region Delete Trainer
        [HttpGet]
        public async Task<IActionResult> Delete(int id ,CancellationToken ct = default)
        {
            var trainer=await trainerService.GetTrainerDetailsAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id ,CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            }
            else
                TempData["ErrorMessage"] = "You Cannot Delete This Trainer";
            return RedirectToAction(nameof(Index));

        }
        #endregion

    }
}
