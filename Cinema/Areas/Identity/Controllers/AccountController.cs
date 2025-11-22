using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private readonly UserManager<AccountController> _UserManager;

        public AccountController(UserManager<AccountController> UserManager)
        {
            _UserManager = UserManager;
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}
