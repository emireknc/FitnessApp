using Microsoft.AspNetCore.Mvc;
using FitnessApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FitnessApp.Models; // Egitmen modelini kullanabilmek için

namespace FitnessApp.Controllers
{
    // Bu Controller'a sadece "Admin" rolündekiler girebilir.
    [Authorize(Roles = "Admin")]
    public class EgitmenController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor: Veritabanı bağlamını (Context) içeri alıyoruz.
        public EgitmenController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Index (Listeleme): Tüm eğitmenleri gösterir
        public async Task<IActionResult> Index()
        {
            var egitmenler = await _context.Egitmenler.ToListAsync();
            return View(egitmenler);
        }

        // 2. Create (GET): Yeni eğitmen ekleme formunu gösterir
        public IActionResult Create()
        {
            return View();
        }

        // 3. Create (POST): Yeni eğitmen kaydını veritabanına ekler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AdSoyad,Uzmanlik,CalismaSaatleri")] Egitmen egitmen)
        {
            // Randevular listesi null geleceği için validasyondan çıkarıyoruz (Hizmetlerdeki gibi)
            ModelState.Remove("Randevular");

            if (ModelState.IsValid)
            {
                _context.Add(egitmen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(egitmen);
        }

        // 4. Edit (GET): Düzenleme formunu gösterir
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var egitmen = await _context.Egitmenler.FindAsync(id);
            if (egitmen == null) return NotFound();

            return View(egitmen);
        }

        // 5. Edit (POST): Eğitmen kaydını günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdSoyad,Uzmanlik,CalismaSaatleri")] Egitmen egitmen)
        {
            if (id != egitmen.Id) return NotFound();

            ModelState.Remove("Randevular");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(egitmen);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Egitmenler.Any(e => e.Id == egitmen.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(egitmen);
        }

        // 6. Delete (GET): Silme onay sayfasını gösterir
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var egitmen = await _context.Egitmenler.FirstOrDefaultAsync(m => m.Id == id);
            if (egitmen == null) return NotFound();

            return View(egitmen);
        }

        // 7. Delete (POST): Eğitmen kaydını siler
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var egitmen = await _context.Egitmenler.FindAsync(id);
            if (egitmen != null)
            {
                _context.Egitmenler.Remove(egitmen);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}