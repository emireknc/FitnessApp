using FitnessApp.Models;
using FitnessApp.ViewModels; //Modelleri çağırdık
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers
{
    public class AccountController : Controller
    {
        //Identity kütüphanesinin yöneticileri
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        //Constructor: Servisleri içeri alıyoruz
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        //GET: Login Sayfasını Göster
        public IActionResult Login()
        {
            return View();
        }

        //POST: Login İşlemini Yap
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            //Kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user != null)
            {
                //Şifreyi kontrol et ve giriş yap
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home"); // Ana sayfaya git
                }
            }

            ModelState.AddModelError("", "Email veya şifre hatalı.");
            return View(model);
        }

        //GET: Register Sayfasını Göster
        public IActionResult Register()
        {
            return View();
        }

        //POST: Kayıt İşlemini Yap
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Yeni kullanıcı nesnesi oluştur
            var user = new AppUser // Artık AppUser kullanıyoruz!
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad // BURAYI EKLE
            };
            

            //Veritabanına kaydet
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                //Kullanıcıya varsayılan olarak "Uye" rolünü ver
                await _userManager.AddToRoleAsync(user, "Uye");

                //Otomatik giriş yaptır ve ana sayfaya at
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            //Hata varsa ekrana yazdır 
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        //Çıkış Yap (Logout)
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}