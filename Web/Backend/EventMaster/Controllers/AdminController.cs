using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
