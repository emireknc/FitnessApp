using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace FitnessApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SalonController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalonController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LISTELEME
        public async Task<IActionResult> Index()
        {
            // Salonları listelerken, bağlı olduğu Hizmet'in adını da çekiyoruz (Include)
            var salonlar = _context.Salonlar.Include(s => s.Hizmet);
            return View(await salonlar.ToListAsync());
        }

        // EKLEME (GET)
        public IActionResult Create()
        {
            // Dropdown için Hizmetler listesini gönderiyoruz
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi");
            return View();
        }

        // EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SalonAdi,Kapasite,HizmetId")] Salon salon)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Hata olursa dropdown'ı tekrar doldur
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", salon.HizmetId);
            return View(salon);
        }

        // DÜZENLEME (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var salon = await _context.Salonlar.FindAsync(id);
            if (salon == null) return NotFound();

            // Dropdown'ı mevcut seçimiyle doldur
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", salon.HizmetId);
            return View(salon);
        }

        // DÜZENLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SalonAdi,Kapasite,HizmetId")] Salon salon)
        {
            if (id != salon.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(salon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", salon.HizmetId);
            return View(salon);
        }

        // SILME (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var salon = await _context.Salonlar
                .Include(s => s.Hizmet)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (salon == null) return NotFound();

            return View(salon);
        }

        // SILME (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var salon = await _context.Salonlar.FindAsync(id);
            if (salon != null)
            {
                _context.Salonlar.Remove(salon);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}