using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GestionScolaire.Controllers;

[Authorize]
public abstract class CrudController<T> : Controller where T : class, IEntity, new()
{
    protected readonly ApplicationDbContext Db;
    protected CrudController(ApplicationDbContext db) => Db = db;
    protected abstract string[] Headers { get; }
    protected abstract IQueryable<T> Query(string? q);
    protected abstract string[] Cells(T x);
    protected virtual void Options(T x) { }

    CrudVm Vm(IEnumerable<T> items) => new(typeof(T).Name, Headers, items.Select(x => new Row(x.Id, Cells(x))).ToList());
    IActionResult Form(T x) { Options(x); return View("CrudForm", x); }
    IActionResult Show(int id, bool delete)
    {
        var x = Query(null).FirstOrDefault(e => e.Id == id);
        if (x is null) return NotFound();
        ViewBag.Delete = delete;
        return View("CrudShow", Vm(new[] { x }));
    }

    public IActionResult Index(string? q) => View("CrudIndex", Vm(Query(q).ToList()));
    public IActionResult Details(int id) => Show(id, false);
    public IActionResult Create() => Form(new T());
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(T model)
    {
        if (!ModelState.IsValid) return Form(model);
        Db.Add(model); Db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    public IActionResult Edit(int id) => Db.Set<T>().Find(id) is T x ? Form(x) : NotFound();
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, T model)
    {
        if (id != model.Id || !Db.Set<T>().Any(e => e.Id == id)) return NotFound();
        if (!ModelState.IsValid) return Form(model);
        Db.Update(model); Db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrateur")]
    public IActionResult Delete(int id) => Show(id, true);
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Administrateur")]
    public IActionResult DeleteConfirmed(int id)
    {
        if (Db.Set<T>().Find(id) is not T x) return NotFound();
        Db.Remove(x); Db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
