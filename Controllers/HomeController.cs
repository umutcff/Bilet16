using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Bilet16.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
