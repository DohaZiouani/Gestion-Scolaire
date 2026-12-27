using GestionScolaire.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace GestionScolaire.Data;

public class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> o) : base(o) { }
    public DbSet<Etudiant> Etudiants => Set<Etudiant>();
    public DbSet<Filiere> Filieres => Set<Filiere>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<Enseignant> Enseignants => Set<Enseignant>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Livre> Livres => Set<Livre>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        var noms = new[] { "Alami", "Bennani", "Chraibi", "Daoudi", "El Fassi" };
        b.Entity<Etudiant>().HasData(noms.Select((n, i) => new Etudiant { Id = i + 1, Nom = n, Prenom = "Etudiant" + (i + 1), Email = $"e{i + 1}@ecole.ma", DateNaissance = new DateTime(2004, 1, i + 1) }));
        b.Entity<Filiere>().HasData(new Filiere { Id = 1, Nom = "Informatique" }, new Filiere { Id = 2, Nom = "Réseaux" }, new Filiere { Id = 3, Nom = "Finance" });
        b.Entity<Inscription>().HasData(Enumerable.Range(1, 5).Select(i => new Inscription { Id = i, EtudiantId = i, FiliereId = (i % 3) + 1, AnneeUniversitaire = "2026-2027", DateInscription = new DateTime(2026, 9, i) }));
        b.Entity<Categorie>().HasData(new Categorie { Id = 1, Libelle = "Roman" }, new Categorie { Id = 2, Libelle = "Science" });
    }
}
