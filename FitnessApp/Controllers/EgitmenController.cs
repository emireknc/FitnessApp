using Microsoft.AspNetCore.Mvc;
using FitnessApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using FitnessApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectList için gerekli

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

        // Helper Metot: Uzmanlık Alanlarını Dropdown için hazırlar
        private void PopulateUzmanlikAlaniDropDownList()
        {
            // Veritabanındaki tüm uzmanlık alanlarını çek ve View'a gönder
            ViewData["UzmanlikAlaniId"] = new SelectList(_context.UzmanlikAlanlari, "Id", "Ad");
        }

        // 1. Index (Listeleme): Tüm eğitmenleri gösterir (Uzmanlık alanı adı da görünecek)
        public async Task<IActionResult> Index()
        {
            // Eager Loading: Egitmenleri çekerken ilişkili UzmanlikAlani'nı da yanına ekle
            var egitmenler = await _context.Egitmenler.Include(e => e.UzmanlikAlani).ToListAsync();
            return View(egitmenler);
        }

        // 2. Create (GET): Yeni eğitmen ekleme formunu gösterir
        public IActionResult Create()
        {
            // Dropdown listesini doldur
            PopulateUzmanlikAlaniDropDownList();
            return View();
        }

        // 3. Create (POST): Yeni eğitmen kaydını veritabanına ekler
        [HttpPost]
        [ValidateAntiForgeryToken]
        // DİKKAT: Artık Uzmanlik ve CalismaSaatleri yok, sadece UzmanlikAlaniId var!
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling")]
        public async Task<IActionResult> Create([Bind("Id,AdSoyad,UzmanlikAlaniId")] Egitmen egitmen)
        {
            // Randevular ve Musaitlik listeleri null geleceği için validasyondan çıkarıyoruz
            ModelState.Remove("Randevular");
            ModelState.Remove("MusaitlikProgrami");

            if (ModelState.IsValid)
            {
                _context.Add(egitmen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Hata varsa formu tekrar gösterirken dropdown'ı yeniden doldur
            PopulateUzmanlikAlaniDropDownList();
            return View(egitmen);
        }

        // 4. Edit (GET): Düzenleme formunu gösterir
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var egitmen = await _context.Egitmenler.FindAsync(id);
            if (egitmen == null) return NotFound();

            // Dropdown listesini doldur
            PopulateUzmanlikAlaniDropDownList();

            return View(egitmen);
        }

        // 5. Edit (POST): Eğitmen kaydını günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        // DİKKAT: Artık Uzmanlik ve CalismaSaatleri yok, sadece UzmanlikAlaniId var!
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AdSoyad,UzmanlikAlaniId")] Egitmen egitmen)
        {
            if (id != egitmen.Id) return NotFound();

            ModelState.Remove("Randevular");
            ModelState.Remove("MusaitlikProgrami");

            if (ModelState.IsValid)
            {
                // ... (Kalan Try-Catch blokları aynı) ...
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

            // Hata varsa formu tekrar gösterirken dropdown'ı yeniden doldur
            PopulateUzmanlikAlaniDropDownList();
            return View(egitmen);
        }

        // 6. Delete (GET): Silme onay sayfasını gösterir
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            // Uzmanlık Alanı adını görebilmek için Include ekledik
            var egitmen = await _context.Egitmenler.Include(e => e.UzmanlikAlani).FirstOrDefaultAsync(m => m.Id == id);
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