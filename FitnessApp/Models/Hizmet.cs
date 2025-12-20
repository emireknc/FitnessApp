using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [Display(Name = "Hizmet Adı")]
        public string HizmetAdi { get; set; } 

        [Display(Name = "Hizmet Açıklaması")]
        public string? Aciklama { get; set; } 

        [Required]
        [Display(Name = "Seans Ücreti (TL)")]
        public decimal Ucret { get; set; }

        [Required]
        [Display(Name = "Varsayılan Süre (Dakika)")]
        public int VarsayilanSureDakika { get; set; } = 60;

        // --- İLİŞKİLER ---
        
        public ICollection<Ders>? Dersler { get; set; }
    }
}