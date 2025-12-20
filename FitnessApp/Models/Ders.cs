using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class Ders
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Lütfen bir ders adı veya başlığı giriniz.")]
        [Display(Name = "Ders Adı")]
        public string Baslik { get; set; } // Örn: "Sabah Yogası"

        [Required]
        [Display(Name = "Ders Tarihi ve Saati")]
        public DateTime TarihSaat { get; set; }

        [Required]
        [Display(Name = "Ders Süresi (Dakika)")]
        public int SureDakika { get; set; } = 60; // Varsayılan 60 dk

        [Required]
        [Display(Name = "Ders Ücreti (TL)")]
        [Column(TypeName = "decimal(18,2)")] // Para birimi için hassas ayar
        public decimal Ucret { get; set; } = 0;

        // --- İLİŞKİLER ---
        public int SalonId { get; set; }
        [ForeignKey("SalonId")]
        public Salon? Salon { get; set; }

        public int EgitmenId { get; set; }
        [ForeignKey("EgitmenId")]
        public Egitmen? Egitmen { get; set; }

        public int HizmetId { get; set; }
        [ForeignKey("HizmetId")]
        public Hizmet? Hizmet { get; set; }

        public ICollection<Randevu>? Randevular { get; set; }
    }
}