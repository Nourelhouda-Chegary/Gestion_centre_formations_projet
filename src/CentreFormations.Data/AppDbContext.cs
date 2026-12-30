using CentreFormations.Data.Entites;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CentreFormations.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<Utilisateur>(options)
{
    public DbSet<Formation> Formations => Set<Formation>();
    public DbSet<SessionFormation> Sessions => Set<SessionFormation>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // tables des comptes et des rôles

        builder.Entity<Utilisateur>(e =>
        {
            e.Property(u => u.Nom).HasMaxLength(100);
            e.Property(u => u.Prenom).HasMaxLength(100);
        });

        builder.Entity<Formation>(e =>
        {
            e.Property(f => f.Code).HasMaxLength(20);
            e.HasIndex(f => f.Code).IsUnique();
            e.Property(f => f.Intitule).HasMaxLength(150);
            e.Property(f => f.Description).HasMaxLength(2000);
            e.Property(f => f.Tarif).HasPrecision(10, 2);
        });

        builder.Entity<SessionFormation>(e =>
        {
            e.HasOne(s => s.Formation).WithMany(f => f.Sessions)
                .HasForeignKey(s => s.FormationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Formateur).WithMany()
                .HasForeignKey(s => s.FormateurId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Inscription>(e =>
        {
            e.Property(i => i.Etat).HasConversion<string>().HasMaxLength(20);
            e.Property(i => i.MotifRefus).HasMaxLength(500);
            e.HasOne(i => i.Candidat).WithMany()
                .HasForeignKey(i => i.CandidatId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Formation).WithMany()
                .HasForeignKey(i => i.FormationId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Session).WithMany(s => s.Inscriptions)
                .HasForeignKey(i => i.SessionId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}