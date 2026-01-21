using System.Diagnostics;
using LastSimulation.Models;
using Microsoft.AspNetCore.Mvc;

namespace LastSimulation.Controllers
{
    public class HomeController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }

      
    }
}
