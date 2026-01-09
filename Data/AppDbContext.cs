using Microsoft.EntityFrameworkCore;
using SCOLARITEWEB.Models;

namespace SCOLARITEWEB.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Etudiant> Etudiants { get; set; }
    public DbSet<Classe> Classes { get; set; }
    public DbSet<Inscription> Inscriptions { get; set; }
    public DbSet<AnneeScolaire> AnneesScolaires { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Etudiant>().HasData(
            new Etudiant { Id = 1, Matricule = "E001", Nom = "DIOP", Prenom = "Ali" },
            new Etudiant { Id = 2, Matricule = "E002", Nom = "FALL", Prenom = "Awa" }
        );

        modelBuilder.Entity<Classe>().HasData(
            new Classe { Id = 1, Code = "L2GL", Libelle = "Licence 2 Génie Logiciel" },
            new Classe { Id = 2, Code = "L3GL", Libelle = "Licence 3 Génie Logiciel" }
        );

        modelBuilder.Entity<AnneeScolaire>().HasData(
            new AnneeScolaire
            {
                Id = 1,
                Code = "2024-2025",
                Libelle = "Année scolaire 2024-2025",
                Statut = StatutAnnee.EnCours
            },
            new AnneeScolaire
            {
                Id = 2,
                Code = "2023-2024",
                Libelle = "Année scolaire 2023-2024",
                Statut = StatutAnnee.Cloturee
            }
        );
    }
}
