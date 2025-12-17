using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FitnessApp.Controllers
{
    [Authorize]
    public class RandevuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RandevuController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Randevu
        public async Task<IActionResult> Index()
        {
            // Admin ise hepsini görsün, Üye ise sadece kendi randevularını
            var query = _context.Randevular
                .Include(r => r.Ders).ThenInclude(d => d.Salon)    // Ders ve Salon bilgisi
                .Include(r => r.Ders).ThenInclude(d => d.Egitmen)  // Ders ve Eğitmen bilgisi
                .Include(r => r.AppUser)                           // Üye bilgisi
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                query = query.Where(r => r.AppUserId == userId);
            }

            return View(await query.OrderByDescending(r => r.Ders.TarihSaat).ToListAsync());
        }

        public async Task<IActionResult> Create()
        {
            // Sadece gelecekteki ve Kontenjanı dolmamış dersleri getir...
            var dersler = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Egitmen)
                .Include(d => d.Hizmet)
                .Include(d => d.Randevular) // Kayıtlı öğrenci sayısını hesaplamak için
                .Where(d => d.TarihSaat > DateTime.Now) // Sadece gelecekteki dersler
                .ToListAsync();

            // Kontenjanı dolanları filtreleyelim
            var musaitDersler = dersler
                .Where(d => (d.Randevular?.Count ?? 0) < (d.Salon?.Kapasite ?? 0)) // Randevu sayısı < Salon Kapasitesi
                .OrderBy(d => d.TarihSaat)
                .ToList();

            return View(musaitDersler);
        }

        // POST: Randevu/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int dersId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Dersin Kontenjanını Kontrol Et
            var ders = await _context.Dersler
                .Include(d => d.Salon)
                .Include(d => d.Randevular)
                .FirstOrDefaultAsync(d => d.Id == dersId);

            if (ders == null)
            {
                TempData["Error"] = "Seçilen ders bulunamadı.";
                return RedirectToAction(nameof(Create));
            }

            int toplamKapasite = ders.Salon?.Kapasite ?? 0;
            int kayitliSayisi = ders.Randevular?.Count ?? 0;

            if (kayitliSayisi >= toplamKapasite)
            {
                TempData["Error"] = $"Bu dersin kontenjanı dolmuştur! Kapasite: {toplamKapasite}";
                return RedirectToAction(nameof(Create));
            }

            // 2. Kullanıcının zaten kaydolup kaydolmadığını kontrol et
            bool alreadyRegistered = await _context.Randevular
                .AnyAsync(r => r.DersId == dersId && r.AppUserId == userId);

            if (alreadyRegistered)
            {
                TempData["Error"] = "Bu derse zaten kayıt oldunuz.";
                return RedirectToAction(nameof(Index));
            }

            // 3. Randevuyu Oluştur
            var randevu = new Randevu
            {
                DersId = dersId,
                AppUserId = userId,
                Durum = "Onaylandı",
                IslemTarihi = DateTime.Now
            };

            _context.Add(randevu);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"{ders.Baslik} dersine başarıyla kayıt oldunuz!";
            return RedirectToAction(nameof(Index)); // Randevularım sayfasına yönlendir
        }
    }
}