using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class EgitmenUzmanlik
    {
        public int Id { get; set; }

        public int EgitmenId { get; set; }
        [ForeignKey("EgitmenId")]
        public Egitmen? Egitmen { get; set; }

        public int UzmanlikAlaniId { get; set; }
        [ForeignKey("UzmanlikAlaniId")]
        public UzmanlikAlani? UzmanlikAlani { get; set; }
    }
}