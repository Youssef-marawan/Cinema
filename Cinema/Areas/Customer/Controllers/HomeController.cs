using Microsoft.AspNetCore.Mvc;

namespace Cinema.Areas.Customer.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
