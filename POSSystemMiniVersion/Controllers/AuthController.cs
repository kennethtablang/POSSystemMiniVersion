using Microsoft.AspNetCore.Mvc;

namespace POSSystemMiniVersion.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
