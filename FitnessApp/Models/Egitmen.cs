using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    public class Egitmen
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        public string? AdSoyad { get; set; }

        // true = Erkek, false = Kadın
        public bool Cinsiyet { get; set; }

        public ICollection<EgitmenUzmanlik> EgitmenUzmanliklari { get; set; } = new List<EgitmenUzmanlik>();
        public ICollection<EgitmenMusaitlik> MusaitlikProgrami { get; set; } = new List<EgitmenMusaitlik>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

        [Required(ErrorMessage = "Mesai başlangıç saati girilmelidir.")]
        [Range(0, 23, ErrorMessage = "Saat 0-23 arasında olmalıdır.")]
        [Display(Name = "Mesai Başlangıç")]
        public int CalismaBaslangic { get; set; }

        [Required(ErrorMessage = "Mesai bitiş saati girilmelidir.")]
        [Range(0, 23, ErrorMessage = "Saat 0-23 arasında olmalıdır.")]
        [Display(Name = "Mesai Bitiş")]
        public int CalismaBitis { get; set; }

    }
}