using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class Salon
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Salon adı zorunludur.")]
        [Display(Name = "Salon Adı")]
        public string? SalonAdi { get; set; }

        [Required]
        [Display(Name = "Kapasite (Kişi Sayısı)")]
        public int Kapasite { get; set; }

        // --- YENİ EKLENEN ALANLAR (PDF Madde 1 Gereği) ---
        [Required]
        [Range(0, 23)]
        [Display(Name = "Açılış Saati (0-23)")]
        public int AcilisSaati { get; set; } = 9; // Varsayılan 09:00

        [Required]
        [Range(0, 23)]
        [Display(Name = "Kapanış Saati (0-23)")]
        public int KapanisSaati { get; set; } = 22; // Varsayılan 22:00
        // ------------------------------------------------

        // İlişki: Bu salonda hangi hizmet veriliyor? (Örn: Yoga)
        public int HizmetId { get; set; }
        [ForeignKey("HizmetId")]
        public Hizmet? Hizmet { get; set; }

        // İlişki: Bu salona ait Randevular
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}