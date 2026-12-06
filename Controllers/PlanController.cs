using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymSystem.Controllers
{
    public class PlanController : Controller

    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        #region GetAllPlans
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var planVM=await planService.GetAllPlansAsync();
            return View(planVM);
        }
        #endregion

        #region Edit Plan

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var PlanVM =await planService.GetPlanToUpdateAsync(id);
            if (PlanVM == null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(PlanVM);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(plan);
            }

            //Update Database
            var result = await planService.UpdatedPlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof (Index));
            }
            else
            {

                ModelState.AddModelError(string.Empty, "Failed To Update Plan , try again later..");
                return View(plan);
            }
          

        }
        #endregion

        #region Active & Deactive Plan
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct = default)
        {
            var result =await planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to Change Plan Status";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
