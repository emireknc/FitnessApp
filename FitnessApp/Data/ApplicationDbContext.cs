using Microsoft.AspNetCore.Identity.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore;
using FitnessApp.Models;

namespace FitnessApp.Data
{
   
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<Egitmen> Egitmenler { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Salon> Salonlar { get; set; }
        public DbSet<UzmanlikAlani> UzmanlikAlanlari { get; set; }
        public DbSet<EgitmenMusaitlik> EgitmenMusaitlikleri { get; set; }
        public DbSet<Ders> Dersler { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Ders - Salon İlişkisi
            builder.Entity<Ders>()
                .HasOne(d => d.Salon)
                .WithMany()
                .HasForeignKey(d => d.SalonId)
                .OnDelete(DeleteBehavior.Restrict); // Salon silinirse Ders silinmesin, hata versin.

            // 2. Ders - Eğitmen İlişkisi
            builder.Entity<Ders>()
                .HasOne(d => d.Egitmen)
                .WithMany()
                .HasForeignKey(d => d.EgitmenId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Ders - Hizmet İlişkisi
            builder.Entity<Ders>()
                .HasOne(d => d.Hizmet)
                .WithMany()
                .HasForeignKey(d => d.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}