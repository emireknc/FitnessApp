using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace FitnessApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EgitmenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EgitmenController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var egitmenler = await _context.Egitmenler
                .Include(e => e.EgitmenUzmanliklari).ThenInclude(eu => eu.UzmanlikAlani)
                .ToListAsync();
            return View(egitmenler);
        }

        public IActionResult Create()
        {
            ViewBag.Uzmanliklar = _context.UzmanlikAlanlari.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Egitmen egitmen, int[] secilenUzmanliklar)
        {
            if (ModelState.IsValid)
            {
                _context.Egitmenler.Add(egitmen);
                await _context.SaveChangesAsync();

                if (secilenUzmanliklar != null)
                {
                    foreach (var id in secilenUzmanliklar)
                    {
                        _context.EgitmenUzmanliklari.Add(new EgitmenUzmanlik { EgitmenId = egitmen.Id, UzmanlikAlaniId = id });
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Uzmanliklar = _context.UzmanlikAlanlari.ToList();
            return View(egitmen);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var egitmen = await _context.Egitmenler.Include(e => e.EgitmenUzmanliklari).FirstOrDefaultAsync(m => m.Id == id);
            if (egitmen == null) return NotFound();

            ViewBag.Uzmanliklar = _context.UzmanlikAlanlari.ToList();
            return View(egitmen);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Egitmen egitmen, int[] secilenUzmanliklar)
        {
            if (id != egitmen.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(egitmen);
                    var eski = _context.EgitmenUzmanliklari.Where(eu => eu.EgitmenId == id);
                    _context.EgitmenUzmanliklari.RemoveRange(eski);

                    if (secilenUzmanliklar != null)
                    {
                        foreach (var uid in secilenUzmanliklar)
                        {
                            _context.EgitmenUzmanliklari.Add(new EgitmenUzmanlik { EgitmenId = id, UzmanlikAlaniId = uid });
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Egitmenler.Any(e => e.Id == egitmen.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Uzmanliklar = _context.UzmanlikAlanlari.ToList();
            return View(egitmen);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var egitmen = await _context.Egitmenler.FirstOrDefaultAsync(m => m.Id == id);
            if (egitmen == null) return NotFound();
            return View(egitmen);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var egitmen = await _context.Egitmenler
                .Include(e => e.EgitmenUzmanliklari)
                .Include(e => e.MusaitlikProgrami)
                .Include(e => e.Randevular)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (egitmen != null)
            {
                // SQL Hatasını Çözen Kritik Müdahale: Önce Dersler ve Randevular temizleniyor
                var bagliDersler = _context.Dersler.Where(d => d.EgitmenId == id);
                _context.Dersler.RemoveRange(bagliDersler);
                _context.EgitmenUzmanliklari.RemoveRange(egitmen.EgitmenUzmanliklari);
                _context.EgitmenMusaitlikleri.RemoveRange(egitmen.MusaitlikProgrami);
                _context.Randevular.RemoveRange(egitmen.Randevular);

                _context.Egitmenler.Remove(egitmen);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var egitmen = await _context.Egitmenler
                .Include(e => e.EgitmenUzmanliklari)
                .ThenInclude(eu => eu.UzmanlikAlani) // Uzmanlık isimlerini görmek için şart
                .FirstOrDefaultAsync(m => m.Id == id);

            if (egitmen == null) return NotFound();

            return View(egitmen);
        }

    }
}