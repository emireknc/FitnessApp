using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace FitnessApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. DERS LİSTESİ
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Egitmen)
                .Include(d => d.Hizmet)
                .Include(d => d.Randevular) // Doluluk hesabı için şart
                .OrderByDescending(d => d.TarihSaat)
                .ToListAsync();

            return View(dersler);
        }

        // 2. YENİ DERS OLUŞTURMA (GET)
        public IActionResult Create()
        {
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi");
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad");
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi");
            return View();
        }

        // 3. YENİ DERSİ KAYDETME (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ders ders)
        {
            if (ModelState.IsValid)
            {
                // Eğitmen Çakışma Kontrolü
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

            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad", ders.EgitmenId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);
            return View(ders);
        }

        // 4. DERS SİLME
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var ders = await _context.Dersler
                .Include(d => d.Salon).Include(d => d.Egitmen).Include(d => d.Hizmet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ders == null) return NotFound();
            return View(ders);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ders = await _context.Dersler.Include(d => d.Randevular).FirstOrDefaultAsync(d => d.Id == id);
            if (ders != null)
            {
                // İlişkili randevuları sil (Foreign Key hatası almamak için)
                if (ders.Randevular.Any()) _context.Randevular.RemoveRange(ders.Randevular);

                _context.Dersler.Remove(ders);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 5. DÜZENLEME
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var ders = await _context.Dersler.FindAsync(id);
            if (ders == null) return NotFound();

            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad", ders.EgitmenId);
            return View(ders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ders ders)
        {
            if (id != ders.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ders);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Dersler.Any(e => e.Id == ders.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad", ders.EgitmenId);
            return View(ders);
        }

        // 🔥 AJAX FİLTRELEME (BU KISIM DÜZELTİLDİ: Esnek Eşleşme)
        [HttpGet]
        public async Task<JsonResult> GetUygunSecenekler(int hizmetId)
        {
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null) return Json(null);

            string hizmetAdi = hizmet.HizmetAdi.ToLower();

            // Eğitmenleri Filtrele
            var tumEgitmenler = await _context.Egitmenler.Include(e => e.UzmanlikAlani).ToListAsync();
            var egitmenListesi = tumEgitmenler.Select(e => new
            {
                id = e.Id,
                ad = e.AdSoyad,
                uzmanlik = e.UzmanlikAlani?.Ad ?? "Belirsiz",
                uygunMu = e.UzmanlikAlani != null &&
                          (hizmetAdi.Contains(e.UzmanlikAlani.Ad.ToLower()) ||
                           e.UzmanlikAlani.Ad.ToLower().Contains(hizmetAdi))
            }).ToList();

            // Salonları Filtrele (Kardiyo/Fitness Sorunu Çözüldü)
            var tumSalonlar = await _context.Salonlar.ToListAsync();
            var salonListesi = tumSalonlar.Select(s => new
            {
                id = s.Id,
                ad = s.SalonAdi + " (Kap: " + s.Kapasite + ")",
                // Kural: İsimler birbirini içeriyorsa UYGUNDUR.
                // Örnek: Hizmet="Kardiyo Egzersiz", Salon="Kardiyo Salonu" -> Eşleşir.
                uygunMu = s.SalonAdi.ToLower().Contains(hizmetAdi) ||
                          hizmetAdi.Contains(s.SalonAdi.ToLower()) ||
                          // Ekstra güvenlik: "Genel Fitness" seçince içinde "Fitness" geçen her yer gelsin.
                          (hizmetAdi.Contains("fitness") && s.SalonAdi.ToLower().Contains("fitness"))
            }).ToList();

            return Json(new { egitmenler = egitmenListesi, salonlar = salonListesi });
        }
    }
}