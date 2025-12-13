using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace FitnessApp.Controllers
{
    [Authorize(Roles = "Admin")] // Sadece Admin erişebilir
    public class DersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. DERS LİSTESİ (PROGRAM)
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Salon) // Salon bilgisi KESİNLİKLE yüklensin.
                .Include(d => d.Egitmen)
                .Include(d => d.Hizmet)
                .Include(d => d.Randevular)
                .OrderByDescending(d => d.TarihSaat)
                .ToListAsync();

            return View(dersler);
        }

        // 2. YENİ DERS OLUŞTURMA SAYFASI
        // 2. YENİ DERS OLUŞTURMA SAYFASI
        public IActionResult Create()
        {
            // 1. SALONLARI DOLDUR (SalonAdi olduğunu biliyoruz)
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi");

            // 🔥 2. EĞİTMENLERİ DOLDUR (KESİN ÇÖZÜM: Modelden gelen AdSoyad kullanıldı)
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad");

            // 3. HİZMETLERİ DOLDUR (HizmetAdi olduğunu biliyoruz)
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi");

            return View();
        }

        // 3. YENİ DERSİ KAYDETME
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ders ders)
        {
            if (ModelState.IsValid)
            {
                // Basit bir çakışma kontrolü (Opsiyonel ama önerilir)
                bool cakismaVar = await _context.Dersler.AnyAsync(d =>
                    d.EgitmenId == ders.EgitmenId &&
                    d.TarihSaat == ders.TarihSaat);

                if (cakismaVar)
                {
                    ModelState.AddModelError("", "Bu eğitmenin bu saatte başka bir dersi var!");
                }
                else
                {
                    _context.Add(ders);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            // Hata varsa dropdownları tekrar doldur
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad", ders.EgitmenId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "Ad", ders.HizmetId);
            return View(ders);
        }

        // 4. DERS SİLME (İPTAL)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ders = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Egitmen)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ders == null) return NotFound();

            return View(ders);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ders = await _context.Dersler.FindAsync(id);
            if (ders != null)
            {
                _context.Dersler.Remove(ders);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}