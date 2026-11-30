using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace GymSystem.Controllers
{
    public class PlanController : Controller

    {
        private readonly IPlanRepository planRepo;
        private readonly IMemberShipRepository memberShipRepo;

        public PlanController(IPlanRepository planRepo,IMemberShipRepository memberShipRepo)
        {
            this.planRepo = planRepo;
            this.memberShipRepo = memberShipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var plans=await planRepo.GetAllASync();
            var planVM = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
            });
            return View(planVM);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default) 
        { 
            var plan =await planRepo.GetByIdAsync(id);
            if (plan == null || !plan.IsActive)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            //you cannot Update Plan Already has Active MemberShip
            var HasMemberShips = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            EditPlanViewModel PlanVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return View(PlanVM);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct )
        {
            var PlanDB = await planRepo.GetByIdAsync(id);
            if (PlanDB == null || !PlanDB.IsActive)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            //you cannot Update Plan Already has Active MemberShip
            var HasMemberShips = await memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberShips)
            {
                //Error Message
                return RedirectToAction(nameof(Index));
            }
            //Ready To Update 
            //Manual Mapping
            //Updated Locally
            PlanDB.Price = plan.Price;
            PlanDB.Description = plan.Description;
            PlanDB.DurationDays = plan.DurationDays;
            PlanDB.UpdatedAt = DateTime.Now;

            //Update Database
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                //Success Message
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed To Update Plan , try again later..");
            return View(plan);
        }
    }
}
