using FitnessApp.Data;
using FitnessApp.Models;
using FitnessApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // ==========================================
        // GİRİŞ & KAYIT İŞLEMLERİ
        // ==========================================

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError("", "Email veya şifre hatalı.");
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad,
                DogumTarihi = model.DogumTarihi,
                Cinsiyet = model.Cinsiyet
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Uye");
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // PROFİL İŞLEMLERİ (EKSİK OLAN KISIM BURASIYDI)
        // ==========================================

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            // Kullanıcının randevularını çekiyoruz
            var randevular = await _context.Randevular
                .Include(r => r.Ders).ThenInclude(d => d.Hizmet)
                .Include(r => r.Ders).ThenInclude(d => d.Egitmen)
                .Include(r => r.Ders).ThenInclude(d => d.Salon)
                .Where(r => r.AppUserId == user.Id)
                .OrderByDescending(r => r.Ders.TarihSaat)
                .ToListAsync();

            ViewBag.Randevular = randevular;

            return View(user);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProfileUpdate(string adSoyad, DateTime dogumTarihi, string cinsiyet)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            user.AdSoyad = adSoyad;
            user.DogumTarihi = dogumTarihi;
            user.Cinsiyet = cinsiyet;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Bilgileriniz güncellendi.";
            }
            else
            {
                TempData["Error"] = "Güncelleme başarısız.";
            }

            return RedirectToAction("Profile");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RandevuIptal(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var randevu = await _context.Randevular
                .Include(r => r.Ders)
                .FirstOrDefaultAsync(r => r.Id == id && r.AppUserId == user.Id);

            if (randevu != null)
            {
                if (randevu.Ders.TarihSaat < DateTime.Now)
                {
                    TempData["Error"] = "Geçmiş tarihli dersleri iptal edemezsiniz.";
                }
                else
                {
                    _context.Randevular.Remove(randevu);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Randevunuz iptal edildi.";
                }
            }
            else
            {
                TempData["Error"] = "Randevu bulunamadı.";
            }

            return RedirectToAction("Profile");
        }

        // ==========================================
        // ADMIN ÜYE YÖNETİMİ
        // ==========================================

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UyeListesi()
        {
            var users = await _userManager.Users.ToListAsync();
            return View(users);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UyeSil(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    TempData["Error"] = "Sistem yöneticileri silinemez!";
                    return RedirectToAction("UyeListesi");
                }

                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Üye başarıyla silindi.";
                }
                else
                {
                    TempData["Error"] = "Silme işlemi sırasında hata oluştu.";
                }
            }
            return RedirectToAction("UyeListesi");
        }
    }
}