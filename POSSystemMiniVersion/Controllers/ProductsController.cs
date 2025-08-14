using Microsoft.AspNetCore.Mvc;

namespace POSSystemMiniVersion.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
