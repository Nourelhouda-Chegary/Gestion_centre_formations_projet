# Gestion_centre_formations_projet
# Gestion d'un centre de formations

Application Web en .NET 10 (Razor Pages), architecture 3-tiers, base MySQL/MariaDB avec XAMPP.

## Installation

1. Installer Visual Studio 2026 (.NET 10) et XAMPP.
2. Démarrer **Apache** et **MySQL** dans XAMPP.
3. Dans phpMyAdmin, créer une base vide nommée `centre_formations`.
4. À la racine du projet, lancer :

```powershell
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;database=centre_formations;user=root;password=" --project src/CentreFormations.Web
dotnet ef database update --project src/CentreFormations.Data --startup-project src/CentreFormations.Web
dotnet run --project src/CentreFormations.Web
```

## Projets

- `CentreFormations.Web` : pages Razor
- `CentreFormations.Business` : règles métier
- `CentreFormations.Data` : entités et accès à la base
- `CentreFormations.Tests` : tests automatiques