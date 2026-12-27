using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace GestionScolaire.Models;

public interface IEntity { int Id { get; set; } }
public class AppUser : IdentityUser { public string Nom { get; set; } = ""; public string Prenom { get; set; } = ""; }

public class Formation
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Intitule { get; set; } = "";
    public string? Description { get; set; }
    [Range(1, int.MaxValue)] public int Duree { get; set; }
    [Range(0, 1000000)] public decimal Prix { get; set; }
}
public class Etudiant : IEntity
{
    public int Id { get; set; }
    [Required] public string Nom { get; set; } = "";
    [Required] public string Prenom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [DataType(DataType.Date)] public DateTime DateNaissance { get; set; } = new(2004, 1, 1);
    // Ex5 Q11 : décommenter APRES la migration InitialCreate
    // public string? Telephone { get; set; }
    public List<Inscription> Inscriptions { get; set; } = new();
}
public class Filiere : IEntity
{
    public int Id { get; set; }
    [Required] public string Nom { get; set; } = "";
    public string? Description { get; set; }
    public List<Inscription> Inscriptions { get; set; } = new();
}
public class Inscription : IEntity
{
    public int Id { get; set; }
    [DataType(DataType.Date)] public DateTime DateInscription { get; set; } = DateTime.Today;
    [Required, RegularExpression(@"\d{4}-\d{4}", ErrorMessage = "Format : 2026-2027")]
    public string AnneeUniversitaire { get; set; } = "2026-2027";
    public int EtudiantId { get; set; }
    public Etudiant? Etudiant { get; set; }
    public int FiliereId { get; set; }
    public Filiere? Filiere { get; set; }
}
public class Enseignant : IEntity
{
    public int Id { get; set; }
    [Required] public string Nom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
}
public class Categorie : IEntity
{
    public int Id { get; set; }
    [Required] public string Libelle { get; set; } = "";
    public List<Livre> Livres { get; set; } = new();
}
public class Livre : IEntity
{
    public int Id { get; set; }
    [Required] public string Titre { get; set; } = "";
    [Required] public string Auteur { get; set; } = "";
    [Required] public string ISBN { get; set; } = "";
    [DataType(DataType.Date)] public DateTime DatePublication { get; set; } = DateTime.Today;
    public bool Disponible { get; set; }
    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
}
public record Row(int Id, string[] Cells);
public record CrudVm(string Titre, string[] Headers, List<Row> Rows);
public class LivreFormVm
{
    public Livre Livre { get; set; } = new();
    public List<Categorie> Categories { get; set; } = new();
}
public class ClientVm
{
    [Required] public string Nom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
}
public class LoginVm
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
}
public class RegisterVm : LoginVm
{
    [Required] public string Nom { get; set; } = "";
    [Required] public string Prenom { get; set; } = "";
}
