using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FitnessApp.Controllers
{
    [Authorize] // Sadece giriş yapmış kullanıcılar girebilir
    public class RandevuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public RandevuController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. RANDEVULARIM (Üye Kendi Randevularını Görür)
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (User.IsInRole("Admin"))
            {
                var tumRandevular = await _context.Randevular
                    .Include(r => r.Salon).ThenInclude(s => s.Hizmet)
                    .Include(r => r.Egitmen)
                    .Include(r => r.AppUser)
                    .OrderByDescending(r => r.Tarih)
                    .ToListAsync();
                return View(tumRandevular);
            }

            // Normal Üye ise SADECE KENDİ randevularını görsün
            var uyeRandevulari = await _context.Randevular
                .Include(r => r.Salon).ThenInclude(s => s.Hizmet)
                .Include(r => r.Egitmen)
                .Where(r => r.AppUserId == user.Id)
                .OrderByDescending(r => r.Tarih)
                .ToListAsync();

            return View(uyeRandevulari);
        }

        // 2. RANDEVU AL (GET) - Formu Göster
        public IActionResult Create()
        {
            // Salonları listelerken Hizmet adını da yanına yazalım (Örn: Yoga Salonu - Yoga)
            var salonlar = _context.Salonlar.Include(s => s.Hizmet)
                .Select(s => new {
                    Id = s.Id,
                    Ad = s.SalonAdi + " (" + s.Hizmet.HizmetAdi + " - Kapasite: " + s.Kapasite + ")"
                }).ToList();

            // Eğitmenleri listelerken Uzmanlık alanını yazalım
            var egitmenler = _context.Egitmenler.Include(e => e.UzmanlikAlani)
                .Select(e => new {
                    Id = e.Id,
                    Ad = e.AdSoyad + " (" + e.UzmanlikAlani.Ad + ")"
                }).ToList();

            ViewData["SalonId"] = new SelectList(salonlar, "Id", "Ad");
            ViewData["EgitmenId"] = new SelectList(egitmenler, "Id", "Ad");

            return View();
        }

        // 3. RANDEVU AL (POST) - Kaydet
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Tarih,SalonId,EgitmenId")] Randevu randevu)
        {
            // Giriş yapmış kullanıcıyı bul
            var user = await _userManager.GetUserAsync(User);
            randevu.AppUserId = user.Id; // Randevuyu bu kullanıcıya ata
            randevu.Durum = "Beklemede"; // Varsayılan durum

            // Basit Validasyon (İleri seviye kontrolleri sonra ekleyeceğiz)
            if (ModelState.IsValid)
            {
                _context.Add(randevu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Hata varsa listeleri tekrar doldur
            // (Yukarıdaki kodun aynısı, hata durumunda ekran boş gelmesin diye)
            var salonlar = _context.Salonlar.Include(s => s.Hizmet)
                .Select(s => new { Id = s.Id, Ad = s.SalonAdi + " (" + s.Hizmet.HizmetAdi + ")" }).ToList();
            var egitmenler = _context.Egitmenler.Include(e => e.UzmanlikAlani)
                .Select(e => new { Id = e.Id, Ad = e.AdSoyad + " (" + e.UzmanlikAlani.Ad + ")" }).ToList();

            ViewData["SalonId"] = new SelectList(salonlar, "Id", "Ad", randevu.SalonId);
            ViewData["EgitmenId"] = new SelectList(egitmenler, "Id", "Ad", randevu.EgitmenId);

            return View(randevu);
        }
        // 4. RANDEVU İPTAL (GET) - Onay Ekranı
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var randevu = await _context.Randevular
                .Include(r => r.Salon)
                .Include(r => r.Egitmen)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (randevu == null) return NotFound();

            // Güvenlik: Eğer kullanıcı Admin değilse ve randevu başkasınınsa silemesin!
            var user = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin") && randevu.AppUserId != user.Id)
            {
                return RedirectToAction("AccessDenied", "Account"); // Veya anasayfaya at
            }

            return View(randevu);
        }

        // 5. RANDEVU İPTAL (POST) - Silme İşlemi
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var randevu = await _context.Randevular.FindAsync(id);

            // Tekrar Güvenlik Kontrolü (Postman gibi araçlarla gelen istekleri engellemek için)
            var user = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin") && randevu.AppUserId != user.Id)
            {
                return Unauthorized();
            }

            if (randevu != null)
            {
                _context.Randevular.Remove(randevu);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}