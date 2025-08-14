using Microsoft.AspNetCore.Mvc;

namespace POSSystemMiniVersion.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
