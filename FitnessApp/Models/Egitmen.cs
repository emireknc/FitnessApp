namespace FitnessApp.Models
{
    public class Egitmen
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } // Eğitmenin tam adı
        public string Uzmanlik { get; set; } // Uzmanlık alanı (Örn: Kilo Verme, Kas Yapma)

        public string CalismaSaatleri { get; set; } // Örn: "09:00-17:00"

        // İlişki: Bir eğitmenin birden fazla randevusu olabilir
        public ICollection<Randevu> Randevular { get; set; }
    }
}