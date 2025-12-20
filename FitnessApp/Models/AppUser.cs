using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
   
    public class AppUser : IdentityUser
    {
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string? AdSoyad { get; set; }

        public DateTime? DogumTarihi { get; set; } 
        public string? Cinsiyet { get; set; }      
    }
}