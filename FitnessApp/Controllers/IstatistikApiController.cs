using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController] // Bu bir REST API olduğunu belirtir
    [Authorize(Roles = "Admin")]
    public class IstatistikApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IstatistikApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/IstatistikApi/GenelOzet
        [HttpGet("GenelOzet")]
        public async Task<IActionResult> GetGenelOzet()
        {
            // LINQ Sorguları ile veritabanından rapor çekme
            var toplamUye = await _context.Users.CountAsync();
            var toplamEgitmen = await _context.Egitmenler.CountAsync();
            var onayliRandevular = await _context.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Onaylandi);

            // En popüler hizmeti LINQ ile bulma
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

        // GET: api/IstatistikApi/UyeRandevuRaporu
        [HttpGet("UyeRandevuRaporu")]
        public async Task<IActionResult> GetUyeRandevuRaporu()
        {
            // Hangi üye kaç tane ONAYLI randevu almış? (Gruplandırma ve Filtreleme örneği)
            var rapor = await _context.Randevular
                .Where(r => r.Durum == RandevuDurumu.Onaylandi)
                .GroupBy(r => r.AppUser.AdSoyad)
                .Select(g => new {
                    UyeAdi = g.Key,
                    ToplamRandevu = g.Count()
                })
                .OrderByDescending(x => x.ToplamRandevu)
                .ToListAsync();

            return Ok(rapor);
        }
    }
}