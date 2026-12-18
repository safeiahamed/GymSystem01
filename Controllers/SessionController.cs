using GymSystem.Services.Interfaces;
using GymSystem.ViewModels.Session;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionSercvice sessionSercvice;

        public SessionController(ISessionSercvice sessionSercvice)
        {
            this.sessionSercvice = sessionSercvice;
        }
        #region Get All Sessions
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await sessionSercvice.GetAllSessionsAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Session Details
        public async Task<IActionResult> Details(int id ,CancellationToken ct = default)
        {
            var result = await sessionSercvice.GetSessionbyIdAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        #endregion

        #region Create Session
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct =default)
        {
            ViewBag.Trainers = new SelectList(await sessionSercvice.GetTrainersForDropDownListAsync(ct), "Id", "Name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = new SelectList(await sessionSercvice.GetTrainersForDropDownListAsync(ct), "Id", "Name");
                return View(createSession);
            }
            var result = await sessionSercvice.CreateSessionAsync(createSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Cannot Create This Session");
                ViewBag.Trainers = new SelectList(await sessionSercvice.GetTrainersForDropDownListAsync(ct), "Id", "Name");
                return View(createSession);
            }
            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Edit Session
        [HttpGet]
        public async Task<IActionResult> Edit (int id,CancellationToken ct = default)
        {
            var session = await sessionSercvice.GetSessionToUpdateAsync(id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Trainers = new SelectList(await sessionSercvice.GetTrainersForDropDownListAsync(ct), "Id", "Name");
            return View(session);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(updateSession);
            }
            var result = await sessionSercvice.UpdateSessionAsync(id, updateSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Update Session ");
                return View(updateSession);
            }
            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete Session
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct=default)
        {
            var session = await sessionSercvice.GetSessionDetailsAsync(id, ct);
            if( session is null )
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id ,CancellationToken ct=default)
        {
            var result = await sessionSercvice.DeleteSessionAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Cannot Delete This Session";
            }
            else
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            return RedirectToAction(nameof(Index));
        }
        
        #endregion
    }
}
