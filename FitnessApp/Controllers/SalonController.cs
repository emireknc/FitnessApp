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
            // Salonları listelerken, bağlı olduğu Hizmet'in adını da çekiyor 
            var salonlar = _context.Salonlar.Include(s => s.Hizmet);
            return View(await salonlar.ToListAsync());
        }

        // EKLEME (GET)
        public IActionResult Create()
        {
            // Dropdown için Hizmetler listesini gönderiyor
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi");
            return View();
        }

        // EKLEME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SalonAdi,Kapasite,HizmetId,AcilisSaati,KapanisSaati")] Salon salon)
        {
            if (ModelState.IsValid)
            {
                _context.Add(salon);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,SalonAdi,Kapasite,HizmetId,AcilisSaati,KapanisSaati")] Salon salon)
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
        // SILME (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Silinecek salonu bul
            var salon = await _context.Salonlar.FindAsync(id);

            if (salon != null)
            {
                // 2. KRİTİK ADIM: Bu salonda yapılacak olan DERSLERİ bul
                var bagliDersler = await _context.Dersler
                    .Include(d => d.Randevular) // Derslere bağlı randevuları da getir
                    .Where(d => d.SalonId == id)
                    .ToListAsync();

                // 3. Önce bu derslere ait RANDEVULARI temizle
                foreach (var ders in bagliDersler)
                {
                    if (ders.Randevular != null && ders.Randevular.Any())
                    {
                        _context.Randevular.RemoveRange(ders.Randevular);
                    }
                }

                // 4. Şimdi DERSLERİ sil 
                _context.Dersler.RemoveRange(bagliDersler);

                // 5. En son SALONU sil 
                _context.Salonlar.Remove(salon);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}