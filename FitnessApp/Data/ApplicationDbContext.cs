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
        public DbSet<EgitmenUzmanlik> EgitmenUzmanliklari { get; set; } // Yeni Tablo
        public DbSet<Ders> Dersler { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Ders>()
                .HasOne(d => d.Salon)
                .WithMany()
                .HasForeignKey(d => d.SalonId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ders>()
                .HasOne(d => d.Egitmen)
                .WithMany()
                .HasForeignKey(d => d.EgitmenId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Ders>()
                .HasOne(d => d.Hizmet)
                .WithMany()
                .HasForeignKey(d => d.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}