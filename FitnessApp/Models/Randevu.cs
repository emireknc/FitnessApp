using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessApp.Models
{
    // Durumları yönetmek için Enum (Seçenek Listesi) tanımlıyoruz
    public enum RandevuDurumu
    {
        Bekliyor,   // 0
        Onaylandi,  // 1
        Reddedildi  // 2
    }

    public class Randevu
    {
        public int Id { get; set; }

        // Randevunun oluşturulduğu an
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // --- İLİŞKİLER ---

        // 1. Hangi Kullanıcı?
        public string? AppUserId { get; set; }
        [ForeignKey("AppUserId")]
        public AppUser? AppUser { get; set; }

        // 2. Hangi Derse Katılıyor? 
        public int DersId { get; set; }
        [ForeignKey("DersId")]
        public Ders? Ders { get; set; }

        // --- YÖNETİM ÖZELLİKLERİ ---

        [Display(Name = "Durum")]
        // Varsayılan olarak "Bekliyor" statüsünde başlar
        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        [Display(Name = "Red Nedeni")]
        // Admin reddederse buraya açıklama yazacak (Boş olabilir)
        public string? RedMesaji { get; set; }
    }
}