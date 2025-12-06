namespace FitnessApp.Models
{
    public class Hizmet
    {
        public int Id { get; set; } // Birincil Anahtar

        public string HizmetAdi { get; set; } // Örn: Yoga, Pilates
        public int Sure { get; set; } // Dakika cinsinden süre
        public decimal Ucret { get; set; } // Hizmet bedeli
        public string Aciklama { get; set; } // Hizmet detayları

        // İlişki: Bu hizmetin dahil olduğu randevular listesi
        public ICollection<Randevu> Randevular { get; set; }
    }
}