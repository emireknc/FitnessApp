using Microsoft.AspNetCore.Mvc;
using FitnessApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace FitnessApp.Controllers
{
    // DİKKAT: Bu Controller'daki tüm aksiyonlara sadece "Admin" rolündekiler girebilir.
    [Authorize(Roles = "Admin")]
    public class HizmetController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor: Veritabanı bağlamını (Context) içeri alıyoruz.
        public HizmetController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Index (Listeleme): Tüm hizmetleri gösterir
        public async Task<IActionResult> Index()
        {
            // Veritabanından Hizmetler tablosundaki tüm verileri çekiyoruz.
            var hizmetler = await _context.Hizmetler.ToListAsync();

            // Verileri Index view'ına gönder.
            return View(hizmetler);
        }

        // 2. Create (GET): Yeni hizmet ekleme formunu gösterir
        public IActionResult Create()
        {
            return View();
        }

        // POST: Hizmet/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Hizmet hizmet)
        {
            // EKLENEN SATIR: Randevular listesi boş geleceği için doğrulamadan çıkarıyoruz.
            ModelState.Remove("Randevular");

            if (ModelState.IsValid)
            {
                _context.Add(hizmet);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Hata varsa ne olduğunu görmek için (Debug için) buraya breakpoint koyabilirsin
            return View(hizmet);
        }

        // 3. Edit (GET): Düzenleme formunu gösterir
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null) return NotFound();

            return View(hizmet);
        }

        // POST: Hizmet/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Models.Hizmet hizmet)
        {
            if (id != hizmet.Id) return NotFound();

            // Validasyon hatasını yine temizliyoruz
            ModelState.Remove("Randevular");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hizmet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Kayıt silinmiş mi diye kontrol et
                    if (!_context.Hizmetler.Any(e => e.Id == hizmet.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(hizmet);
        }

        // 4. Delete (GET): Silme onay sayfasını gösterir
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var hizmet = await _context.Hizmetler.FirstOrDefaultAsync(h => h.Id == id);
            if (hizmet == null) return NotFound();

            return View(hizmet);
        }

        // POST: Hizmet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // İlişkili dersleri de kontrol etmek için Include ekledik
            var hizmet = await _context.Hizmetler
                .Include(h => h.Dersler)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hizmet != null)
            {
                // GÜVENLİK KONTROLÜ: Eğer bu hizmete bağlı dersler varsa silme!
                if (hizmet.Dersler != null && hizmet.Dersler.Any())
                {
                    // Kullanıcıya hata mesajı gösterip sayfada tutuyoruz
                    TempData["Error"] = "Bu hizmete ait tanımlı dersler var! Önce o dersleri silmelisiniz.";
                    return RedirectToAction(nameof(Index)); // veya Delete view'ına geri döndürebilirsin
                }

                _context.Hizmetler.Remove(hizmet);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Hizmet başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

    }

}
