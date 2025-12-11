using FitnessApp.Data;
using FitnessApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class UzmanlikController : Controller
{
    private readonly ApplicationDbContext _context;

    public UzmanlikController(ApplicationDbContext context)
    {
        _context = context;
    }

    // LISTELEME (Index)
    public async Task<IActionResult> Index()
    {
        return View(await _context.UzmanlikAlanlari.ToListAsync());
    }

    // EKLEME (Create - GET)
    public IActionResult Create()
    {
        return View();
    }

    // EKLEME (Create - POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Ad")] UzmanlikAlani uzmanlik)
    {
        if (ModelState.IsValid)
        {
            _context.Add(uzmanlik);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(uzmanlik);
    }

    // DÜZENLEME (Edit - GET)
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var uzmanlik = await _context.UzmanlikAlanlari.FindAsync(id);
        if (uzmanlik == null) return NotFound();
        return View(uzmanlik);
    }

    // DÜZENLEME (Edit - POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad")] UzmanlikAlani uzmanlik)
    {
        if (id != uzmanlik.Id) return NotFound();

        if (ModelState.IsValid)
        {
            _context.Update(uzmanlik);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(uzmanlik);
    }

    // SILME (Delete - GET)
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var uzmanlik = await _context.UzmanlikAlanlari.FirstOrDefaultAsync(m => m.Id == id);
        if (uzmanlik == null) return NotFound();
        return View(uzmanlik);
    }

    // SILME (Delete - POST)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var uzmanlik = await _context.UzmanlikAlanlari.FindAsync(id);
        if (uzmanlik != null)
        {
            _context.UzmanlikAlanlari.Remove(uzmanlik);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}