using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        // Randevunun oluşturulduğu an (Log tutmak için)
        public DateTime IslemTarihi { get; set; } = DateTime.Now;

        // --- İLİŞKİLER ---

        // 1. Hangi Kullanıcı?
        public string? AppUserId { get; set; }
        [ForeignKey("AppUserId")]
        public AppUser? AppUser { get; set; }

        // 2. Hangi Derse Katılıyor? (Tüm detaylar Ders objesinin içinde)
        public int DersId { get; set; }
        [ForeignKey("DersId")]
        public Ders? Ders { get; set; }

        [Display(Name = "Durum")]
        public string Durum { get; set; } = "Onaylandı"; // Admin açtıysa direkt onaylı düşebilir
    }
}