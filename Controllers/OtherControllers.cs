using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace GestionScolaire.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
    [Authorize] public IActionResult Membre() => Content("Page réservée aux utilisateurs connectés");
    [Authorize(Roles = "Administrateur")] public IActionResult Admin() => Content("Page réservée aux administrateurs");
}
public class FormationController : Controller
{
    static readonly List<Formation> Data = new() { new() { Id = 1, Intitule = "ASP.NET Core", Duree = 30, Prix = 2000 } };
    Formation? Get(int id) => Data.FirstOrDefault(f => f.Id == id);
    public IActionResult Index(string? q, decimal? prixMax) => View(Data.Where(f =>
        (q == null || f.Intitule.Contains(q, StringComparison.OrdinalIgnoreCase)) && (prixMax == null || f.Prix <= prixMax)).ToList());
    public IActionResult Details(int id) => Get(id) is { } f ? View(f) : NotFound();
    public IActionResult Create() => View("Form", new Formation());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Formation m)
    {
        if (!ModelState.IsValid) return View("Form", m);
        m.Id = Data.Count == 0 ? 1 : Data.Max(f => f.Id) + 1;
        Data.Add(m);
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Edit(int id) => Get(id) is { } f ? View("Form", f) : NotFound();
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Formation m)
    {
        var i = Data.FindIndex(f => f.Id == id);
        if (i < 0 || id != m.Id) return NotFound();
        if (!ModelState.IsValid) return View("Form", m);
        Data[i] = m;
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Delete(int id) => Get(id) is { } f ? View(f) : NotFound();
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id) { Data.RemoveAll(f => f.Id == id); return RedirectToAction(nameof(Index)); }
}
public class ClientController : Controller
{
    public IActionResult Index() => View(new ClientVm());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(ClientVm m)
    {
        if (!ModelState.IsValid) return View(m);
        HttpContext.Session.SetString("Nom", m.Nom);
        HttpContext.Session.SetString("Email", m.Email);
        return RedirectToAction(nameof(Profil));
    }
    public IActionResult Profil()
    {
        var n = (HttpContext.Session.GetInt32("Visites") ?? 0) + 1;
        HttpContext.Session.SetInt32("Visites", n);
        ViewBag.Visites = n;
        ViewBag.Nom = HttpContext.Session.GetString("Nom");
        ViewBag.Email = HttpContext.Session.GetString("Email");
        return View();
    }
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Deconnexion() { HttpContext.Session.Clear(); return RedirectToAction(nameof(Index)); }
}
public class AccountController : Controller
{
    readonly UserManager<AppUser> _users; readonly SignInManager<AppUser> _signIn;
    public AccountController(UserManager<AppUser> u, SignInManager<AppUser> s) { _users = u; _signIn = s; }
    public IActionResult Register() => View(new RegisterVm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm m)
    {
        if (!ModelState.IsValid) return View(m);
        var u = new AppUser { UserName = m.Email, Email = m.Email, Nom = m.Nom, Prenom = m.Prenom };
        var r = await _users.CreateAsync(u, m.Password);
        if (!r.Succeeded) { foreach (var e in r.Errors) ModelState.AddModelError("", e.Description); return View(m); }
        await _users.AddToRoleAsync(u, "Utilisateur");
        await _signIn.SignInAsync(u, false);
        return RedirectToAction("Index", "Home");
    }
    public IActionResult Login() => View(new LoginVm());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm m, string? returnUrl)
    {
        if (ModelState.IsValid && (await _signIn.PasswordSignInAsync(m.Email, m.Password, false, true)).Succeeded)
            return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
        ModelState.AddModelError("", "Connexion impossible");
        return View(m);
    }
    public IActionResult AccessDenied() => Content("Accès refusé");
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await _signIn.SignOutAsync(); return RedirectToAction("Index", "Home"); }
}
