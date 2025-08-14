using Microsoft.AspNetCore.Mvc;

namespace POSSystemMiniVersion.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
