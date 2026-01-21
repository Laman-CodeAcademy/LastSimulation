using Microsoft.AspNetCore.Mvc;

namespace LastSimulation.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
