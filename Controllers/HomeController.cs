using Digimedia.DAL;
using Microsoft.AspNetCore.Mvc;

namespace Digimedia.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController( AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var projects = _context.projects.ToList();
            return View(projects);
        }
    }
}
