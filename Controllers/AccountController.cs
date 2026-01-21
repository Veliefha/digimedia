using Microsoft.AspNetCore.Mvc;

namespace Digimedia.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }
    }
}
