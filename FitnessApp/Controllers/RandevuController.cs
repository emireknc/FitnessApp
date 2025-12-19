using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FitnessApp.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public RandevuController(ApplicationDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 1. LİSTELEME
        public async Task<IActionResult> Index()
        {
            var query = _context.Randevular
                .Include(r => r.Ders).ThenInclude(d => d.Salon)
                .Include(r => r.Ders).ThenInclude(d => d.Egitmen)
                .Include(r => r.Ders).ThenInclude(d => d.Hizmet)
                .Include(r => r.AppUser)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                query = query.Where(r => r.AppUserId == userId);
            }

            var result = User.IsInRole("Admin")
                ? await query.OrderBy(r => r.Durum).ThenByDescending(r => r.KayitTarihi).ToListAsync()
                : await query.OrderByDescending(r => r.Ders.TarihSaat).ToListAsync();

            return View(result);
        }

        // 2. DERS SEÇİM EKRANI
        public async Task<IActionResult> Create()
        {
            var musaitDersler = await _context.Dersler
                .Include(d => d.Salon).Include(d => d.Egitmen).Include(d => d.Hizmet)
                .Include(d => d.Randevular)
                .Where(d => d.TarihSaat > DateTime.Now)
                .OrderBy(d => d.TarihSaat)
                .ToListAsync();
            return View(musaitDersler);
        }

        // 3. KAYIT OL (Kritik Revizyonlar Burada)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int dersId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var ders = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Randevular)
                .FirstOrDefaultAsync(d => d.Id == dersId);

            if (ders == null) return NotFound();

            // 1. Zaten Kayıtlı mı? (Bekleyen veya Onaylanan varsa tekrar kaydolamaz)
            bool zatenVar = await _context.Randevular
                .AnyAsync(r => r.DersId == dersId && r.AppUserId == userId && r.Durum != RandevuDurumu.Reddedildi);

            if (zatenVar)
            {
                TempData["Error"] = "Bu derse zaten kayıt talebiniz bulunmaktadır.";
                // 🔥 HATA VARSA AYNI SAYFADA KALIYORUZ (Create sayfasına dönüyoruz)
                return RedirectToAction(nameof(Create));
            }

            // 2. Kontenjan Kontrolü (Sadece ONAYLANANLAR yer kaplar)
            int onayliSayisi = ders.Randevular.Count(r => r.Durum == RandevuDurumu.Onaylandi);
            int kapasite = ders.Salon?.Kapasite ?? 0;

            if (onayliSayisi >= kapasite)
            {
                TempData["Error"] = "Maalesef bu dersin kontenjanı dolmuştur!";
                return RedirectToAction(nameof(Create));
            }

            // 3. Kayıt Oluştur
            var randevu = new Randevu
            {
                DersId = dersId,
                AppUserId = userId,
                Durum = RandevuDurumu.Bekliyor, // Yönetici onayı bekler
                KayitTarihi = DateTime.Now
            };

            _context.Add(randevu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Kayıt talebiniz alındı, yönetici onayı bekleniyor.";
            return RedirectToAction(nameof(Index)); // Başarılıysa Randevularım'a git
        }

        // --- ADMIN İŞLEMLERİ ---
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Onayla(int id)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu != null)
            {
                randevu.Durum = RandevuDurumu.Onaylandi;
                randevu.RedMesaji = null;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Reddet(int id, string redNedeni)
        {
            var randevu = await _context.Randevular.FindAsync(id);
            if (randevu != null)
            {
                randevu.Durum = RandevuDurumu.Reddedildi;
                randevu.RedMesaji = redNedeni;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> GecmisiTemizle()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var silinecekler = await _context.Randevular
                .Include(r => r.Ders)
                .Where(r => r.AppUserId == userId &&
                           (r.Durum == RandevuDurumu.Reddedildi || r.Ders.TarihSaat < DateTime.Now))
                .ToListAsync();

            if (silinecekler.Any())
            {
                _context.Randevular.RemoveRange(silinecekler);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Eski ve reddedilen kayıtlar temizlendi.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}