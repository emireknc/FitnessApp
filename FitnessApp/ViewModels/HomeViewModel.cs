using System.Collections.Generic;
using FitnessApp.Models; // Hizmet ve Ders class'larını buradan tanıyacak

namespace FitnessApp.ViewModels
{
    public class HomeViewModel
    {
        // Giriş yapmamışlar için Fiyat Listesi
        public IEnumerable<Hizmet> Hizmetler { get; set; }

        // Giriş yapmışlar için Gelecek Dersler
        public IEnumerable<Ders> GelecekDersler { get; set; }
    }
}