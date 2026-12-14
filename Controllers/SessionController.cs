using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers
{
    public class SessionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
