using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class IstatistikApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IstatistikApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("GenelOzet")]
        public async Task<IActionResult> GetGenelOzet()
        {
            var toplamUye = await _context.Users.CountAsync();
            var toplamEgitmen = await _context.Egitmenler.CountAsync();
            var onayliRandevular = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Onaylandi);

            var enPopulerHizmet = await _context.Randevular
                .Include(r => r.Ders).ThenInclude(d => d.Hizmet)
                .GroupBy(r => r.Ders.Hizmet.HizmetAdi)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync() ?? "Yok";

            return Ok(new
            {
                uyeSayisi = toplamUye,
                egitmenSayisi = toplamEgitmen,
                randevuSayisi = onayliRandevular,
                populerHizmet = enPopulerHizmet
            });
        }

        [HttpGet("MusaitEgitmenler")]
        public async Task<IActionResult> GetMusaitEgitmenler(DateTime? tarih)
        {
            if (tarih == null) tarih = DateTime.Now;

            int gunId = (int)tarih.Value.DayOfWeek;
            if (gunId == 0) gunId = 7;

            // Filtreleme: Uzmanlıklar listelendi
            var musaitEgitmenler = await _context.EgitmenMusaitlikleri
                .Include(m => m.Egitmen).ThenInclude(e => e.EgitmenUzmanliklari).ThenInclude(eu => eu.UzmanlikAlani)
                .Where(m => m.Gun == gunId)
                .Select(m => new
                {
                    EgitmenAdi = m.Egitmen.AdSoyad,
                    Uzmanliklar = m.Egitmen.EgitmenUzmanliklari.Select(eu => eu.UzmanlikAlani.Ad).ToList(),
                    CalismaSaatleri = $"{m.BaslangicSaati}:00 - {m.BitisSaati}:00"
                })
                .ToListAsync();

            return Ok(musaitEgitmenler);
        }
    }
}