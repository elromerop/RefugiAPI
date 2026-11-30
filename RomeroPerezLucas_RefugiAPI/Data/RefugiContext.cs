using Microsoft.EntityFrameworkCore;
using RomeroPerezLucas_RefugiAPI.Models;

namespace RomeroPerezLucas_RefugiAPI.Data;

public class RefugiContext : DbContext
{
    public RefugiContext() { }

    public DbSet<Animal> Animal { get; set; }
    public DbSet<Xip> Xip { get; set; }
    public DbSet<Adoptant> Adoptant { get; set; }
    public DbSet<Voluntari> Voluntari { get; set; }
    public DbSet<Visita> Visita { get; set; }
    
    public RefugiContext(DbContextOptions<RefugiContext> options) : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Xip)
            .WithOne(x => x.Animal)
            .HasForeignKey<Animal>("XipID")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Animal>()
            .HasOne(an => an.Adoptant)
            .WithMany(ad => ad.Animals)
            .HasForeignKey("AdoptantID")
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Voluntari>()
            .HasMany(v => v.Animals)
            .WithMany(a => a.Voluntaris)
            .UsingEntity(c => c.ToTable("Cura"));

        modelBuilder.Entity<Animal>()
            .Property(a => a.Especie)
            .HasConversion<string>();
        
        modelBuilder.Entity<Voluntari>()
            .Property(v => v.Torn)
            .HasConversion<string>();
        
        modelBuilder.Entity<Visita>()
            .Property(v => v.Motiu)
            .HasConversion<string>();

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Mare)
            .WithMany(a => a.Cries)
            .HasForeignKey("MareID")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Visita>()
            .HasOne(v => v.Animal)
            .WithMany(a => a.Visites)
            .HasForeignKey("AnimalID")
            .OnDelete(DeleteBehavior.Cascade);
    }
}