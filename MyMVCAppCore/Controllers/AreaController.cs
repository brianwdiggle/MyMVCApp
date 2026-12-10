using Microsoft.AspNetCore.Mvc;

namespace MVCAppCore.Controllers
{
    public class AreaController : Controller
    {
        // GET: Area
        public IActionResult Index()
        {
            return View();
        }
    }
}

