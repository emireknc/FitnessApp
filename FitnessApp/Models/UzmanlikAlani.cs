using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Models
{
    // Eğitmenlerin uzmanlık alanlarını standardize etmek için.
    public class UzmanlikAlani
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Uzmanlık Adı")]
        public string? Ad { get; set; }

        // İlişki: Bu uzmanlığa sahip eğitmenler
        public ICollection<Egitmen> Egitmenler { get; set; } = new List<Egitmen>();
    }
}