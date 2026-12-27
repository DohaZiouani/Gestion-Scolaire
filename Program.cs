using GestionScolaire.Data;
using GestionScolaire.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddIdentity<AppUser, IdentityRole>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.User.RequireUniqueEmail = true;
    o.SignIn.RequireConfirmedEmail = false; // pas de serveur e-mail en TP
}).AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => o.IdleTimeout = TimeSpan.FromMinutes(20));

var app = builder.Build();
app.UseRequestLocalization("en-US"); // point décimal
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("catalogue", "catalogue", new { controller = "Formation", action = "Index" });
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

// Initialisation des rôles et de l'administrateur (après "database update")
using (var scope = app.Services.CreateScope())
{
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    foreach (var r in new[] { "Administrateur", "Utilisateur" })
        if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));
    const string mail = "admin@ecole.ma";
    if (await users.FindByEmailAsync(mail) is null)
    {
        var admin = new AppUser { UserName = mail, Email = mail, Nom = "Admin", Prenom = "Ecole" };
        if ((await users.CreateAsync(admin, "Admin123!")).Succeeded)
            await users.AddToRoleAsync(admin, "Administrateur");
    }
}
app.Run();
