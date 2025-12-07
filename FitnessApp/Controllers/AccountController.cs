using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FitnessApp.ViewModels; //Modelleri çağırdık

namespace FitnessApp.Controllers
{
    public class AccountController : Controller
    {
        //Identity kütüphanesinin yöneticileri
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        //Constructor: Servisleri içeri alıyoruz
        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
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

            //Yeni kullanıcı nesnesi oluştur
            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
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