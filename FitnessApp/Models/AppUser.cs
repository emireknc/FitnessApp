using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    // IdentityUser'dan miras alarak ek alanlar ekliyoruz
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string? AdSoyad { get; set; }

        [Display(Name = "Telefon Numarası")]
        [Phone]
        public string? Telefon { get; set; }
    }
}