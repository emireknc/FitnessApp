# Spor Salonu Yönetim Sistemi (FitnessApp)

Bu proje, Sakarya Üniversitesi **Web Programlama** dersi 2025-2026 Güz Dönemi proje ödevi kapsamında geliştirilmiştir.

## 🎯Projenin Amacı
ASP.NET Core MVC mimarisi kullanılarak; spor salonu hizmetlerinin, antrenörlerin uzmanlık alanlarının ve üye randevularının yönetilebildiği, ayrıca yapay zeka (Gemini AI) desteği ile kişiye özel egzersiz önerileri sunabilen kapsamlı bir web uygulamasıdır.

##  Kullanılan Teknolojiler
* **Platform:** .NET 8.0
* **Mimari:** ASP.NET Core MVC
* **Veritabanı:** SQL Server / Entity Framework Core (Code-First)
* **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript
* **Yapay Zeka:** Google Gemini API
* **Versiyon Kontrol:** Git & GitHub

## 👤 Geliştirici Bilgileri
* **Adı Soyadı:** Yusuf Emir EKİNCİ
* **Öğrenci No:** B231210007
* **Ders Grubu:** 1B

## ⚙️ Kurulum ve Çalıştırma
1. Projeyi bilgisayarınıza klonlayın.
2. `appsettings.json` dosyasındaki Connection String'i kendi sunucunuza göre düzenleyin.
3. **Önemli:** Google Gemini API anahtarınızı `appsettings.json` veya `appsettings.Development.json` dosyasına ekleyin.
4. Package Manager Console üzerinden veritabanını oluşturun:
   ```powershell
   Update-Database