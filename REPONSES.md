# Réponses – Série ASP.NET Core MVC & EF Core

**Doha Ziouani** · GitHub : https://github.com/DohaZiouani

## Lancer le projet (.NET 8 SDK + SQL Server LocalDB)
    cd GestionScolaire
    dotnet tool install --global dotnet-ef --version 8.0.11
    dotnet restore
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    dotnet run
Puis (Ex5 Q11) : décommenter Telephone dans Models/Models.cs et exécuter
    dotnet ef migrations add AddTelephoneToEtudiant
    dotnet ef database update
    dotnet ef migrations list
Adresse : http://localhost:5000 — Admin : admin@ecole.ma / Admin123!
Ces commandes servent aussi de procédure de création de la base.

## Ex1
**1. .NET Framework / .NET** : .NET Framework est lié à Windows et n'évolue plus (maintenance). .NET (ex .NET Core) est multiplateforme, open source, modulaire et plus performant.
**2. Caractéristiques** : Windows/Linux/macOS ; bonnes performances (JIT, Kestrel, asynchrone) ; open source ; dépendances via NuGet ; écosystème riche (ASP.NET Core, EF Core, MAUI).
**3.** `dotnet new mvc -n GestionEtudiants` (dans le code fourni, un seul projet GestionScolaire regroupe tous les exercices).
**4.** Program.cs : services et pipeline. appsettings.json : configuration. .csproj : framework cible et paquets. launchSettings.json : profils de lancement en développement.
**5.** Controllers : traitent les requêtes. Models : données et règles. Views : interface Razor. wwwroot : fichiers statiques.
**6. Injection de dépendances** : le conteneur crée et fournit les objets dont une classe a besoin, ce qui réduit le couplage. Exemple : `builder.Services.AddScoped<IEtudiantService, EtudiantService>();`
**7. Middlewares** : composants qui traitent la requête et la réponse. Ils s'exécutent dans l'ordre d'ajout à l'aller et en ordre inverse au retour : StaticFiles, Routing, Session, Authentication, Authorization, endpoints.
- **Singleton** : une instance pour l'application. **Scoped** : une par requête. **Transient** : une à chaque demande.
- **Kestrel** : serveur web multiplateforme intégré qui reçoit les requêtes HTTP.
- **appsettings.json** : modifier la configuration sans toucher au code, par environnement (les secrets restent hors du dépôt).

## Ex2
- **GET** lit une ressource (paramètres dans l'URL). **POST** envoie des données qui modifient l'état.
- **ModelState.IsValid** vérifie la liaison et les règles de validation du modèle.
- **RedirectToAction** applique Post/Redirect/Get et évite une double insertion à l'actualisation.

## Ex3
- **Session** : données côté serveur, le navigateur garde un identifiant en cookie. **Cookie** : données côté client, taille limitée, durée configurable.
- **AddSession** enregistre les services ; **UseSession** charge la session pour chaque requête.
- **Mémoire** : propre à un serveur, perdue au redémarrage. **Distribuée** (Redis, SQL Server) : partagée entre serveurs. AddDistributedMemoryCache reste en réalité locale.
- **Après fermeture du navigateur** : pas de garantie. Le cookie de session est en principe supprimé (sauf restauration par le navigateur) et les données expirent côté serveur après inactivité.

## Ex4
- **Model** : données et règles. **View** : affichage. **Controller** : reçoit la requête, coordonne et choisit la réponse.
- Logique métier hors du contrôleur : réutilisation, tests et maintenance plus simples.
- **ViewModel** : quand la vue a besoin de données combinées ou d'une partie seulement de l'entité, et pour éviter la sur-affectation (over-posting).

## Ex5
- **Code First** : les classes génèrent la base via les migrations. **Database First** : les classes sont générées depuis une base existante.
- **DbContext** : session avec la base (requêtes, suivi, sauvegarde). **DbSet** : collection d'une entité, généralement une table.
- **Migration** : description versionnée des changements. **database update** : applique ces changements à la base.
- **One-to-One** : un étudiant / un profil. **One-to-Many** : une catégorie / plusieurs livres. **Many-to-Many** : étudiants / cours, via une table de jointure.
- **Include** charge une relation ; **ThenInclude** charge une relation de cette relation.

## Ex6
- **Authentication** : qui êtes-vous ? **Authorization** : qu'avez-vous le droit de faire ?
- **UserManager** : gère les comptes (création, mot de passe, rôles).
- **SignInManager** : gère la connexion et la déconnexion.
- Mots de passe jamais en clair : une fuite les exposerait tous. Identity stocke un hachage salé.
- **Tests** : anonyme → /Etudiant redirige vers la connexion ; utilisateur → accès mais suppression et /Home/Admin refusés ; admin → tout autorisé.

## TP de synthèse – architecture
MVC avec Controllers, Models, Data (DbContext) et Views. Un contrôleur CRUD générique (CrudController) factorise les opérations communes. Identity gère les comptes et les rôles, les sessions l'espace client, EF Core la persistance SQL Server.
À ajouter par vos soins : les captures d'écran.
