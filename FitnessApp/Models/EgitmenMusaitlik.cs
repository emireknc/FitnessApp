using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class EgitmenMusaitlik
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Gün")]
        public int Gun { get; set; } // Pazartesi=1, Salı=2, ... Pazar=7

        [Required]
        [Display(Name = "Başlangıç Saati")]
        public int BaslangicSaati { get; set; } // 9 (Sabah 9)

        [Required]
        [Display(Name = "Bitiş Saati")]
        public int BitisSaati { get; set; } // 17 (Akşam 5)

        // İlişki: Hangi Eğitmene ait?
        public int EgitmenId { get; set; }
        [ForeignKey("EgitmenId")]
        public Egitmen? Egitmen { get; set; }
    }
}