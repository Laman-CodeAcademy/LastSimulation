using Microsoft.AspNetCore.Mvc;

namespace LastSimulation.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
