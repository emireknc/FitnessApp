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

        public DateTime? DogumTarihi { get; set; } // Yeni
        public string? Cinsiyet { get; set; }      // Yeni (Erkek/Kad
    }
}