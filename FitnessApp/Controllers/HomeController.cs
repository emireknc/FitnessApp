using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Models;
using FitnessApp.ViewModels;
using FitnessApp.Data;

namespace FitnessApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel();

            if (User.Identity.IsAuthenticated)
            {
                
                model.GelecekDersler = await _context.Dersler
                    .Include(d => d.Hizmet)
                    .Include(d => d.Egitmen)
                    .Include(d => d.Randevular)
                    .Include(d => d.Salon) // <--- EKSÝK OLAN PARÇA BUYDU
                    .Where(d => d.TarihSaat > DateTime.Now)
                    .OrderBy(d => d.TarihSaat)
                    .Take(6)
                    .ToListAsync();
            }
            else
            {
                model.Hizmetler = await _context.Hizmetler.ToListAsync();
            }

            return View(model);
        }

        public IActionResult Privacy() { return View(); }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() { return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }); }
    }
}