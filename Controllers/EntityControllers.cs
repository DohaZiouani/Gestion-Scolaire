using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace GestionScolaire.Controllers;

public class EtudiantController : CrudController<Etudiant>
{
    public EtudiantController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Nom", "Prénom", "Email", "Naissance", "Inscriptions" };
    protected override IQueryable<Etudiant> Query(string? q)
    {
        var s = Db.Etudiants.Include(e => e.Inscriptions).ThenInclude(i => i.Filiere).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            s = s.Where(e => e.Nom.Contains(q) || e.Email.Contains(q) || e.Inscriptions.Any(i => i.Filiere!.Nom.Contains(q)));
        return s;
    }
    protected override string[] Cells(Etudiant e) => new[] { e.Nom, e.Prenom, e.Email, e.DateNaissance.ToString("dd/MM/yyyy"),
        string.Join(", ", e.Inscriptions.Select(i => $"{i.Filiere?.Nom} ({i.AnneeUniversitaire})")) };
}
public class FiliereController : CrudController<Filiere>
{
    public FiliereController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Nom", "Description", "Étudiants inscrits" };
    protected override IQueryable<Filiere> Query(string? q) => Db.Filieres.Include(f => f.Inscriptions).ThenInclude(i => i.Etudiant)
        .Where(f => q == null || f.Nom.Contains(q));
    protected override string[] Cells(Filiere f) => new[] { f.Nom, f.Description ?? "",
        string.Join(", ", f.Inscriptions.Select(i => $"{i.Etudiant?.Nom} {i.Etudiant?.Prenom}")) };
}
public class EnseignantController : CrudController<Enseignant>
{
    public EnseignantController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Nom", "Email" };
    protected override IQueryable<Enseignant> Query(string? q) => Db.Enseignants.Where(e => q == null || e.Nom.Contains(q));
    protected override string[] Cells(Enseignant e) => new[] { e.Nom, e.Email };
}
public class InscriptionController : CrudController<Inscription>
{
    public InscriptionController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Étudiant", "Filière", "Date", "Année" };
    protected override IQueryable<Inscription> Query(string? q) => Db.Inscriptions.Include(i => i.Etudiant).Include(i => i.Filiere)
        .Where(i => q == null || i.Etudiant!.Nom.Contains(q));
    protected override string[] Cells(Inscription i) => new[] { i.Etudiant?.Nom ?? "", i.Filiere?.Nom ?? "", i.DateInscription.ToString("dd/MM/yyyy"), i.AnneeUniversitaire };
    protected override void Options(Inscription x)
    {
        ViewData["opt_EtudiantId"] = new SelectList(Db.Etudiants.ToList(), "Id", "Nom", x.EtudiantId);
        ViewData["opt_FiliereId"] = new SelectList(Db.Filieres.ToList(), "Id", "Nom", x.FiliereId);
    }
}
public class CategorieController : CrudController<Categorie>
{
    public CategorieController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Libellé" };
    protected override IQueryable<Categorie> Query(string? q) => Db.Categories.Where(c => q == null || c.Libelle.Contains(q));
    protected override string[] Cells(Categorie c) => new[] { c.Libelle };
}
public class LivreController : CrudController<Livre>
{
    public LivreController(ApplicationDbContext db) : base(db) { }
    protected override string[] Headers => new[] { "Titre", "Auteur", "ISBN", "Publication", "Disponible", "Catégorie" };
    protected override IQueryable<Livre> Query(string? q)
    {
        var s = Db.Livres.Include(l => l.Categorie).Where(l => q == null || l.Titre.Contains(q) || l.Auteur.Contains(q));
        if (Request.Query["dispo"] == "true") s = s.Where(l => l.Disponible);
        return s;
    }
    protected override string[] Cells(Livre l) => new[] { l.Titre, l.Auteur, l.ISBN, l.DatePublication.ToString("dd/MM/yyyy"), l.Disponible ? "Oui" : "Non", l.Categorie?.Libelle ?? "" };
    protected override void Options(Livre x) => ViewData["opt_CategorieId"] = new SelectList(Db.Categories.ToList(), "Id", "Libelle", x.CategorieId);

    // Ex4 Q7 : formulaire basé sur un ViewModel
    public IActionResult Ajouter() => View(new LivreFormVm { Categories = Db.Categories.ToList() });
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Ajouter(LivreFormVm vm)
    {
        if (!Db.Categories.Any(c => c.Id == vm.Livre.CategorieId)) ModelState.AddModelError("Livre.CategorieId", "Catégorie invalide");
        if (!ModelState.IsValid) { vm.Categories = Db.Categories.ToList(); return View(vm); }
        Db.Add(vm.Livre); Db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
