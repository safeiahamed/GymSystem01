using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.MemberShip;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            this.memberShipService = memberShipService;
        }
        #region Get All MemberShips
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberShips = await memberShipService.GetAllMemberShipsAsync(ct);

            return View(memberShips);
        }
        #endregion

        #region Create MemberShip

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await memberShipService.GetMembersForDropDownListAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShipService.GetPlansForDropDownListAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip ,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(createMemberShip);
            }
            var result = await memberShipService.CreateMemberShipAsync(createMemberShip, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Cannot Create This MemberShip");
                return View(createMemberShip);
            }
            TempData["SuccessMessage"] = "MemberShip Created Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Cancel MemberShip

        [HttpPost]
        public async Task<IActionResult> Cancel(int id ,CancellationToken ct = default)
        {
            var result=await memberShipService.CancelMemberShipAsync(id , ct);
            if (result)
            {
                TempData["SuccessMessage"] = "MemberShip Cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Cancel This MemberShip";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
