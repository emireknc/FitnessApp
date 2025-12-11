using Microsoft.AspNetCore.Identity;
using FitnessApp.Models;

namespace FitnessApp.Data
{
    public static class DbSeeder
    {
        //Bu metod veritabanında rol ve admin yoksa oluşturacak
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            //Kullanıcı ve Rol yöneticilerini çağırıyoruz
            var userManager = service.GetService<UserManager<AppUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            //1. Roller Var mı? Yoksa oluştur.
            await CreateRoleAsync(roleManager, "Admin");
            await CreateRoleAsync(roleManager, "Uye");

            //2. Admin Kullanıcısı Var mı?
            //DİKKAT: Kendi numaranı buraya yaz!
            string adminEmail = "b231210007@sakarya.edu.tr";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                var newAdmin = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    AdSoyad = "Yusuf Emir Ekinci"
                };

                //Kullanıcıyı oluştur(Şifre: sau)
                await userManager.CreateAsync(newAdmin, "sau");

                //Kullanıcıya Admin rolünü ata
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }

        private static async Task CreateRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}