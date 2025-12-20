using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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

        // 3. KAYIT OL (Çakışma Kontrolü Eklendi)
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

            // KONTROL 1: Zaten bu derse kayıtlı mı?
            bool zatenVar = await _context.Randevular
                .AnyAsync(r => r.DersId == dersId && r.AppUserId == userId && r.Durum != RandevuDurumu.Reddedildi);

            if (zatenVar)
            {
                TempData["Error"] = "Bu derse zaten kayıt talebiniz bulunmaktadır.";
                return RedirectToAction(nameof(Create));
            }

            // Saat Çakışması Kontrolü (Hoca Madde 3)
            // Üyenin aynı saatte başka bir ONAYLI veya BEKLEYEN randevusu var mı?
            // Dersin 1 saat sürdüğünü varsayarak aralık kontrolü yapıyoruz.
            bool saatCakismasi = await _context.Randevular
                .Include(r => r.Ders)
                .AnyAsync(r => r.AppUserId == userId &&
                               r.Durum != RandevuDurumu.Reddedildi &&
                               r.Ders.TarihSaat < ders.TarihSaat.AddHours(1) &&
                               ders.TarihSaat < r.Ders.TarihSaat.AddHours(1));

            if (saatCakismasi)
            {
                TempData["Error"] = "Seçtiğiniz saatte zaten başka bir randevunuz veya onay bekleyen talebiniz var!";
                return RedirectToAction(nameof(Create));
            }

            // KONTROL 3: Kontenjan Kontrolü
            int onayliSayisi = ders.Randevular.Count(r => r.Durum == RandevuDurumu.Onaylandi);
            int kapasite = ders.Salon?.Kapasite ?? 0;

            if (onayliSayisi >= kapasite)
            {
                TempData["Error"] = "Maalesef bu dersin kontenjanı dolmuştur!";
                return RedirectToAction(nameof(Create));
            }

            // Kayıt Oluştur
            var randevu = new Randevu
            {
                DersId = dersId,
                AppUserId = userId,
                Durum = RandevuDurumu.Bekliyor,
                KayitTarihi = DateTime.Now
            };

            _context.Add(randevu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Kayıt talebiniz alındı, yönetici onayı bekleniyor.";
            return RedirectToAction(nameof(Index));
        }

        // --- ADMIN İŞLEMLERİ ---
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Onayla(int id)
        {
            var randevu = await _context.Randevular
                .Include(r => r.Ders).ThenInclude(d => d.Salon)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (randevu != null)
            {
                int onayliSayisi = await _context.Randevular
                    .CountAsync(r => r.DersId == randevu.DersId && r.Durum == RandevuDurumu.Onaylandi);

                int kapasite = randevu.Ders?.Salon?.Kapasite ?? 0;

                if (onayliSayisi >= kapasite)
                {
                    TempData["Error"] = "Bu dersin kontenjanı dolmuş! Daha fazla kişiyi onaylayamazsınız.";
                    return RedirectToAction(nameof(Index));
                }

                randevu.Durum = RandevuDurumu.Onaylandi;
                randevu.RedMesaji = null;
                await _context.SaveChangesAsync();
                TempData["Success"] = "Randevu başarıyla onaylandı.";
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var randevu = await _context.Randevular
                .Include(r => r.Ders)
                .FirstOrDefaultAsync(r => r.Id == id && r.AppUserId == userId);

            if (randevu == null)
            {
                TempData["Error"] = "Randevu bulunamadı veya size ait değil.";
                return RedirectToAction(nameof(Index));
            }

            if (randevu.Ders.TarihSaat < DateTime.Now)
            {
                TempData["Error"] = "Geçmiş tarihli dersleri iptal edemezsiniz.";
            }
            else
            {
                _context.Randevular.Remove(randevu);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Randevu başarıyla iptal edildi, kontenjan boşa çıktı.";
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")] // Sadece admin düzenleyebilsin
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var randevu = await _context.Randevular.Include(r => r.AppUser).FirstOrDefaultAsync(r => r.Id == id);
            if (randevu == null) return NotFound();

            ViewData["DersId"] = new SelectList(_context.Dersler.Include(d => d.Hizmet).Select(d => new {
                Id = d.Id,
                Ad = $"{d.Hizmet.HizmetAdi} - {d.TarihSaat:dd.MM HH:mm}"
            }), "Id", "Ad", randevu.DersId);

            // View'da göstermek için üye adını taşıyoruz
            ViewBag.UyeAdSoyad = randevu.AppUser?.AdSoyad ?? "Bilinmeyen Üye";

            return View(randevu);
        }

        // POST: Randevu/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Randevu randevu)
        {
            if (id != randevu.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Sadece izin verilen alanları güncelliyoruz (Güvenlik için)
                    var mevcutRandevu = await _context.Randevular.FindAsync(id);
                    if (mevcutRandevu == null) return NotFound();

                    mevcutRandevu.DersId = randevu.DersId;
                    mevcutRandevu.Durum = randevu.Durum;
                    mevcutRandevu.RedMesaji = randevu.RedMesaji;
                    // Kayıt tarihi değişmemeli

                    _context.Update(mevcutRandevu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Randevular.Any(e => e.Id == randevu.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            // Hata varsa listeyi tekrar doldur
            ViewData["DersId"] = new SelectList(_context.Dersler, "Id", "Baslik", randevu.DersId);
            return View(randevu);
        }

    }
}