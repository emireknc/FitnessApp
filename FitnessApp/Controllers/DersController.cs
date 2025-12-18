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
        // --- SİLME İŞLEMLERİ ---

        // GET: Ders/Delete/5 (Silme Onay Sayfası)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ders = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Egitmen)
                .Include(d => d.Hizmet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (ders == null) return NotFound();

            return View(ders);
        }

        // POST: Ders/Delete/5 (Silme İşlemi)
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

        // --- DÜZENLEME İŞLEMLERİ ---

        // GET: Ders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ders = await _context.Dersler.FindAsync(id);
            if (ders == null) return NotFound();

            // Dropdownları mevcut seçime göre doldur
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);

            // Eğitmenleri getir
            var egitmenListesi = _context.Egitmenler
                 .Select(e => new { Id = e.Id, AdSoyad = e.AdSoyad }).ToList();
            ViewData["EgitmenId"] = new SelectList(egitmenListesi, "Id", "AdSoyad", ders.EgitmenId);

            return View(ders);
        }

        // POST: Ders/Edit/5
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
            // Hata varsa listeleri tekrar doldur
            ViewData["SalonId"] = new SelectList(_context.Salonlar, "Id", "SalonAdi", ders.SalonId);
            ViewData["HizmetId"] = new SelectList(_context.Hizmetler, "Id", "HizmetAdi", ders.HizmetId);
            return View(ders);
        }

        // AJAX ÇAĞRISI İÇİN YARDIMCI METOT (GÜNCELLENDİ: Disabled Mantığı)
        [HttpGet]
        public async Task<JsonResult> GetUygunSecenekler(int hizmetId)
        {
            // 1. Seçilen Hizmeti Bul
            var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
            if (hizmet == null) return Json(null);

            string hizmetAdi = hizmet.HizmetAdi.ToLower(); // Küçük harf toleransı için

            // --- EĞİTMENLER ---
            // Hepsini çekiyoruz ama "Uygunluk" kontrolü yapıyoruz
            var tumEgitmenler = await _context.Egitmenler
                .Include(e => e.UzmanlikAlani)
                .ToListAsync();

            var egitmenListesi = tumEgitmenler.Select(e => new
            {
                id = e.Id,
                ad = e.AdSoyad,
                uzmanlik = e.UzmanlikAlani?.Ad ?? "Belirsiz",
                // Kural: Uzmanlık alanı hizmet adını içeriyor mu?
                uygunMu = e.UzmanlikAlani != null &&
                          (hizmetAdi.Contains(e.UzmanlikAlani.Ad.ToLower()) ||
                           e.UzmanlikAlani.Ad.ToLower().Contains(hizmetAdi))
            }).ToList();

            // --- SALONLAR ---
            // Burada "İsim Benzerliği" kuralını uyguluyoruz.
            // Eğer salon adında "Yoga" geçiyorsa ve ders "Yoga" ise -> Uygun.
            // Eğer salon adı genel bir şeyse (Örn: "Stüdyo A") -> Her derse Uygun sayalım (Opsiyonel).
            // Şimdilik senin istediğin sıkı filtreyi yapıyorum:

            var tumSalonlar = await _context.Salonlar.ToListAsync();

            var salonListesi = tumSalonlar.Select(s => new
            {
                id = s.Id,
                ad = s.SalonAdi + " (Kap: " + s.Kapasite + ")",
                // Kural: Salon adı hizmet adını içeriyor mu? Veya Hizmet salon adını içeriyor mu?
                // Örn: Salon="Yoga Stüdyo", Hizmet="Sabah Yogası" -> Eşleşir.
                uygunMu = s.SalonAdi.ToLower().Contains(hizmetAdi) ||
                          hizmetAdi.Contains(s.SalonAdi.ToLower())
            }).ToList();

            return Json(new { egitmenler = egitmenListesi, salonlar = salonListesi });
        }
    }
}