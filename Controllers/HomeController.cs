using Examin.Data;
using Microsoft.AspNetCore.Mvc;

namespace Examin.Controllers
{
    public class HomeController : Controller
    {
        private ExaminDbContext _context { get; }
        public HomeController(ExaminDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.products.Where(c =>!c.IsDeleted));
        }
    }
}
