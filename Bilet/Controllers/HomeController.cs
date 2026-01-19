using Bilet.Data;
using Bilet.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var team = await _context.Teams.Include(t => t.Profession).ToListAsync();

           
  
            return View(team);
        }
    }
}
