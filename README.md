# Gestion Scolaire

Application web ASP.NET Core MVC et Entity Framework Core, réalisée dans le cadre du TP du chapitre 3 (EMSI Tanger).

## Fonctionnalités

- Authentification et rôles (Administrateur, Utilisateur) avec ASP.NET Core Identity
- Gestion des étudiants, filières, enseignants et inscriptions (CRUD, recherche, validation)
- Bibliothèque : livres et catégories
- Catalogue de formations avec filtre par intitulé et prix
- Espace client basé sur les sessions

## Technologies

ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server LocalDB, Bootstrap 5.

## Installation

Prérequis : SDK .NET 8 ou plus récent, SQL Server LocalDB.

```
dotnet tool install --global dotnet-ef --version 8.0.11
set DOTNET_ROLL_FORWARD=Major
dotnet ef database update
dotnet run
```

La ligne `set DOTNET_ROLL_FORWARD=Major` est nécessaire si seul .NET 10 est installé.

L'application est accessible sur http://localhost:5000. Le compte administrateur de démonstration est défini dans `Program.cs`.

## Documents

- [Rapport](Rapport_GestionScolaire.pdf)
- [Réponses aux questions](REPONSES.md)

## Auteur

Doha Ziouani - https://github.com/DohaZiouani
