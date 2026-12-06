using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberService;

        //inject MemberService From DI Container
        public MemberController(IMemberServices memberService)
        {
            this.memberService = memberService;
        }
        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);

            return View(result);
        }
        #endregion

        #region Get Members Details

        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDeatailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        } 
        #endregion
    }
}
