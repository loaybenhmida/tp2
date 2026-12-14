# Auto Rent — TP Séance 2 (ASP.NET Core 10 MVC + EF Core)

Application web dynamique de gestion d'une agence de location de voitures (**Auto Rent**), réalisée avec **ASP.NET Core 10 MVC**, **Entity Framework Core 10** et **SQL Server LocalDB**.

## Fonctionnalités

- **Vitrine client (`/`)** : Page d'accueil **Auto Rent** inspirée du TP Séance 1, affichant dynamiquement le catalogue complet des véhicules depuis la base de données (marque, modèle, matricule, année, tarif journalier, disponibilité, catégorie et photo).
- **Gestion des Catégories (`/CategoryVoiture`)** : CRUD complet (`Index`, `Details`, `Create`, `Edit`, `Delete`) avec upload d'images sur disque dans `wwwroot/uploads/categories/category_{id}.{ext}` et stockage de l'URL relative en base.
- **Gestion de la Flotte (`/Voiture`)** : CRUD complet avec relation **1-N** vers `CategoryVoiture`, Eager Loading (`.Include(v => v.CategoryVoiture)`), et liste déroulante dynamique (`SelectList`).
- **Architecture** : MVC + Repository Pattern (`ICategoryVoitureRepository`, `IVoitureRepository`) + Injection de Dépendances (`Scoped`) + Initialisation automatique (`DbInitializer`).

## Prérequis

- Visual Studio 2022 / 2026 (charge de travail développement web ASP.NET) avec le SDK **.NET 10**
- SQL Server LocalDB (`(localdb)\mssqllocaldb`)

## Démarrage

1. Ouvrir `LocationVoitures.sln` dans Visual Studio.
2. Appliquer la migration EF Core dans la **Console du Gestionnaire de package** :

   ```powershell
   Update-Database
   ```

   (ou en terminal : `dotnet ef database update --project LocationVoitures.Web`)
3. Lancer l'application avec `Ctrl+F5`.
4. Au premier lancement, `DbInitializer` peuple automatiquement la base avec **3 catégories** (`Citadine`, `Berline`, `Commerciale`) et **4 véhicules**.

## Structure du projet

```text
LocationVoitures.Web/
├── Controllers/   HomeController, CategoryVoitureController, VoitureController
├── Data/          ApplicationDbContext, DbInitializer
├── Migrations/    Migrations EF Core (InitialCreate)
├── Models/        CategoryVoiture, Voiture, ErrorViewModel
├── Repositories/  ICategoryVoitureRepository, CategoryVoitureRepository, IVoitureRepository, VoitureRepository
├── Views/         Home, CategoryVoiture, Voiture, Shared
└── wwwroot/       css, js, uploads/categories
```
