namespace FitnessApp.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        public DateTime RandevuTarihi { get; set; } // Randevunun tarihi ve saati
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now; // Kayıt anı

        public bool OnayDurumu { get; set; } // Yönetici onayı (True/False)

        // İlişkiler (Foreign Keys)

        // Hangi hizmet?
        public int HizmetId { get; set; }
        public Hizmet Hizmet { get; set; }

        // Hangi eğitmen?
        public int EgitmenId { get; set; }
        public Egitmen Egitmen { get; set; }

        // Üye Id (Identity entegrasyonu sonra yapılacak)
        public string UyeId { get; set; }
    }
}