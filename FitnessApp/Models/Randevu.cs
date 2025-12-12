using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Randevu Tarihi ve Saati")]
        [DataType(DataType.DateTime)]
        public DateTime Tarih { get; set; }

        // Kimin randevusu? (FK: AppUser Id)
        public string? AppUserId { get; set; }// Custom user modelimizin ID'si
        [ForeignKey("AppUserId")]
        public AppUser? AppUser { get; set; }

        //Hangi eğitmenle?
        public int EgitmenId { get; set; }
        [ForeignKey("EgitmenId")]
        public Egitmen? Egitmen { get; set; }

        //Hangi salonda?
        public int SalonId { get; set; }
        [ForeignKey("SalonId")]
        public Salon? Salon { get; set; }

        [Display(Name = "Durum")]
        public string? Durum { get; set; } = "Beklemede"; // Onaylandı/Reddedildi/Beklemede
    }
}