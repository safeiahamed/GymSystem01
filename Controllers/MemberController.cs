using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Member;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberService;
        private readonly IAttachmentService attachmentService;

        //inject MemberService From DI Container
        public MemberController(IMemberServices memberService,IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }
        #region Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);

            return View(result);
        }
        #endregion

        #region Get Members Details
        [Authorize]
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

        #region Create Member
        [Authorize(Roles ="Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember)
        {
            if (!ModelState.IsValid)
            {
                return View(newMember);
            }
            var result=await memberService.AddAsync(newMember);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Create Member");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully!";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit Member
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,UpdateMemberViewModel updateMember,CancellationToken ct=default)
        {
            if(!ModelState.IsValid){ return View(updateMember); }
            var result = await memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update this Member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Member
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var member =await memberService.GetMemberDeatailsAsync(id, ct);
            if( member is null )
            {
                TempData["ErrorMessage"] = "Member Not Found ";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else TempData["ErrorMessage"] = "Cannot Delete this Member";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region GetMemberPhoto
        [HttpGet]
        public async Task<IActionResult> Photo(int id,CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (photo is null) return NotFound();
            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if(file is null ) return NotFound();
            return File(file.Value.stream, file.Value.contentType);
        }
        #endregion
    }
}
