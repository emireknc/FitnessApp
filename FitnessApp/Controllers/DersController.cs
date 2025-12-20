using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;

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

        // --- LİSTELEME ---
        public async Task<IActionResult> Index()
        {
            var dersler = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Egitmen)
                .Include(d => d.Hizmet)
                .Include(d => d.Randevular)
                .OrderByDescending(d => d.TarihSaat)
                .ToListAsync();

            return View(dersler);
        }

        // --- EKLEME (GET) ---
        public IActionResult Create()
        {
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi");
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad");
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi");
            return View();
        }

        // --- EKLEME (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ders ders)
        {
            if (ModelState.IsValid)
            {
                var dersBitis = ders.TarihSaat.AddMinutes(ders.SureDakika);

                // 1. SALON ÇALIŞMA SAATİ KONTROLÜ
                var secilenSalon = await _context.Salonlar.FindAsync(ders.SalonId);
                if (secilenSalon != null)
                {
                    bool salonKapali = ders.TarihSaat.Hour < secilenSalon.AcilisSaati ||
                                       dersBitis.Hour > secilenSalon.KapanisSaati ||
                                       (dersBitis.Hour == secilenSalon.KapanisSaati && dersBitis.Minute > 0);

                    if (salonKapali)
                    {
                        ModelState.AddModelError("", $"Hata: Seçilen salon kapalı. ({secilenSalon.AcilisSaati}:00 - {secilenSalon.KapanisSaati}:00)");
                    }
                }

                // 2. EĞİTMEN MESAİ SAATİ KONTROLÜ
                var egitmen = await _context.Egitmenler.FindAsync(ders.EgitmenId);
                if (egitmen != null)
                {
                    bool egitmenMesaiDisi = ders.TarihSaat.Hour < egitmen.CalismaBaslangic ||
                                            dersBitis.Hour > egitmen.CalismaBitis ||
                                            (dersBitis.Hour == egitmen.CalismaBitis && dersBitis.Minute > 0);

                    if (egitmenMesaiDisi)
                    {
                        ModelState.AddModelError("", $"Hata: Eğitmen mesai saatleri dışında. ({egitmen.CalismaBaslangic}:00 - {egitmen.CalismaBitis}:00)");
                    }
                }

                // 3. EĞİTMEN ÇAKIŞMA KONTROLÜ
                if (ModelState.IsValid)
                {
                    bool cakismaVar = await _context.Dersler.AnyAsync(d =>
                        d.EgitmenId == ders.EgitmenId &&
                        ders.TarihSaat < d.TarihSaat.AddMinutes(d.SureDakika) &&
                        dersBitis > d.TarihSaat);

                    if (cakismaVar)
                    {
                        ModelState.AddModelError("", "Eğitmenin bu saatte başka bir dersi var.");
                    }
                    else
                    {
                        _context.Add(ders);
                        await _context.SaveChangesAsync();
                        return RedirectToAction(nameof(Index));
                    }
                }
            }

            // Hata durumunda dropdownları tekrar doldur
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["EgitmenId"] = new SelectList(_context.Egitmenler, "Id", "AdSoyad", ders.EgitmenId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);
            return View(ders);
        }

        // --- DÜZENLEME (GET) ---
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

        // --- DÜZENLEME (POST) ---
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
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu.");
                }
            }
            return View(ders);
        }

        // --- SİLME ---
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var ders = await _context.Dersler
                .Include(d => d.Salon).Include(d => d.Egitmen).Include(d => d.Hizmet)
                .FirstOrDefaultAsync(m => m.Id == id);
            return View(ders);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ders = await _context.Dersler.Include(d => d.Randevular).FirstOrDefaultAsync(d => d.Id == id);
            if (ders != null)
            {
                if (ders.Randevular != null) _context.Randevular.RemoveRange(ders.Randevular);
                _context.Dersler.Remove(ders);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // --- AJAX: DİNAMİK FİLTRELEME VE MESAİ KONTROLÜ ---
        [HttpGet]
        public async Task<JsonResult> GetUygunSecenekler(int hizmetId, string dersSaati)
        {
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null || string.IsNullOrEmpty(dersSaati)) return Json(new { egitmenler = new List<object>(), salonlar = new List<object>() });

            // Tarih ve Saat bilgisini parse et
            if (!DateTime.TryParse(dersSaati, out DateTime secilenZaman))
                return Json(new { egitmenler = new List<object>(), salonlar = new List<object>() });

            int secilenSaat = secilenZaman.Hour;
            string hizmetAdi = hizmet.HizmetAdi.ToUpper(new CultureInfo("tr-TR"));

            // EĞİTMENLER: Branş + Mesai kontrolü
            var tumEgitmenler = await _context.Egitmenler
                .Include(e => e.EgitmenUzmanliklari).ThenInclude(eu => eu.UzmanlikAlani).ToListAsync();

            var egitmenListesi = tumEgitmenler.Select(e => new {
                id = e.Id,
                ad = e.AdSoyad + " (" + e.CalismaBaslangic + ":00-" + e.CalismaBitis + ":00)",
                // Branş uzmanlığı var mı VE mesai saatleri içinde mi?
                uygunMu = e.EgitmenUzmanliklari.Any(eu => eu.UzmanlikAlani != null &&
                          (hizmetAdi.Contains(eu.UzmanlikAlani.Ad.ToUpper(new CultureInfo("tr-TR"))) ||
                           eu.UzmanlikAlani.Ad.ToUpper(new CultureInfo("tr-TR")).Contains(hizmetAdi))) &&
                          (secilenSaat >= e.CalismaBaslangic && secilenSaat < e.CalismaBitis)
            }).ToList();

            // SALONLAR: Hizmet eşleşmesi + Çalışma saati kontrolü
            var tumSalonlar = await _context.Salonlar.ToListAsync();
            var salonListesi = tumSalonlar.Select(s => new {
                id = s.Id,
                ad = s.SalonAdi + " (" + s.AcilisSaati + ":00-" + s.KapanisSaati + ":00)",
                uygunMu = (s.HizmetId == hizmetId) && (secilenSaat >= s.AcilisSaati && secilenSaat < s.KapanisSaati)
            }).ToList();

            return Json(new { egitmenler = egitmenListesi, salonlar = salonListesi });
        }
    }
}