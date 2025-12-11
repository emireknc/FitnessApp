using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class Egitmen
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string? AdSoyad { get; set; }

        //Uzmanlık string'i yerine ID kullanıyoruz!
        public int UzmanlikAlaniId { get; set; }
        [ForeignKey("UzmanlikAlaniId")]
        public UzmanlikAlani? UzmanlikAlani { get; set; }

        //Çalışma Saatleri string'i yerine Musaitlik tablosu
        public ICollection<EgitmenMusaitlik> MusaitlikProgrami { get; set; } = new List<EgitmenMusaitlik>();

        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}