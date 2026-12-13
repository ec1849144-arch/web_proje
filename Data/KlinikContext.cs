using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class KlinikContext(DbContextOptions<KlinikContext> options) : DbContext(options)
{
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<Hekim> Hekimler => Set<Hekim>();
    public DbSet<Yetkinlik> Yetkiler => Set<Yetkinlik>();
    public DbSet<Mesai> Saatler => Set<Mesai>();

    public DbSet<Hayvan> Hayvanlar => Set<Hayvan>();
    public DbSet<Asi> Asilar => Set<Asi>();

    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Randevu>().HasOne<Hayvan>().WithMany()
            .HasForeignKey(r => r.HayvanId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Randevu>().HasOne<Hekim>().WithMany()
            .HasForeignKey(r => r.HekimId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Randevu>().HasOne<Hizmet>().WithMany()
            .HasForeignKey(r => r.HizmetId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Hayvan>().HasIndex(h => h.SahipId);
        modelBuilder.Entity<Hayvan>().HasMany(h => h.Asilar).WithOne()
            .HasForeignKey(a => a.HayvanId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Hekim>().HasIndex(h => h.Hesap).IsUnique();
        var yetki = modelBuilder.Entity<Yetkinlik>();
        yetki.HasKey(y => new { y.HekimId, y.HizmetId });
        yetki.HasOne<Hekim>().WithMany().HasForeignKey(y => y.HekimId);
        yetki.HasOne<Hizmet>().WithMany().HasForeignKey(y => y.HizmetId);
        modelBuilder.Entity<Mesai>().HasOne<Hekim>().WithMany()
            .HasForeignKey(m => m.HekimId).OnDelete(DeleteBehavior.Cascade);
    }
}
