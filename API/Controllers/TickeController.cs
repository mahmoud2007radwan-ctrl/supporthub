using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class TickeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
