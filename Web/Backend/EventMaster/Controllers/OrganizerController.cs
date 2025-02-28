using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Controllers
{
    public class OrganizerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
