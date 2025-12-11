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

        // İlişki: Bu salonda hangi hizmet veriliyor? (Örn: Yoga)
        public int HizmetId { get; set; }
        [ForeignKey("HizmetId")]
        public Hizmet? Hizmet { get; set; }

        // İlişki: Bu salona ait Randevular
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}