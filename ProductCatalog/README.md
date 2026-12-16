# ProductCatalog - Démonstration Clean Architecture (.NET 8)

Projet pédagogique correspondant à l'illustration : gestion de produits avec Domain, Application, Infrastructure et API.

## Dépendances
- **Domain** : aucune référence aux autres projets ; règles prix > 0, stock >= 0, nom obligatoire.
- **Application** : référence Domain ; `ProductService` utilise `IProductRepository` défini dans Application.
- **Infrastructure** : référence Domain et Application ; EF Core + SQL Server implémentent le contrat.
- **Api** : référence Application et Infrastructure uniquement pour la composition DI ; endpoints HTTP + Swagger.
- **Tests** : tests unitaires du Domain sans base de données.

## Prérequis
.NET SDK 8, SQL Server accessible, accès NuGet pour restaurer les packages. La configuration par défaut utilise l'authentification Windows sur l'instance `LAPTOP-0PK7EMSO\SQLEXPRESS`, comme dans SSMS, et la base `ProductCatalogDb`.

## SQL Server (optionnel : exemple Docker)
```bash
docker run --name product-sql -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=Your_strong_password123 -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
```
Ne pas réutiliser ce mot de passe en production. Remplacer la chaîne de connexion via secret utilisateur ou variable d'environnement.

## Initialiser la base et lancer
Depuis la racine du projet :
```bash
dotnet restore src/ProductCatalog.Api/ProductCatalog.Api.csproj
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update --project src/ProductCatalog.Infrastructure --startup-project src/ProductCatalog.Api
dotnet run --project src/ProductCatalog.Api --launch-profile http
```
La migration initiale est déjà incluse ; `database update` crée notamment la table `Products`. La chaîne par défaut dans `appsettings.json` utilise l'identité Windows du compte qui lance l'API. Si le nom de serveur dans SSMS est différent, remplacez `LAPTOP-0PK7EMSO\SQLEXPRESS` par ce nom et adaptez la base. Pour l'exemple Docker ci-dessus, configurez plutôt une chaîne avec l'identifiant `sa` et le mot de passe du conteneur via les secrets utilisateur (`dotnet user-secrets`) ou une variable d'environnement.
Swagger : http://localhost:5080/swagger

## Tester
```bash
dotnet test tests/ProductCatalog.Tests/ProductCatalog.Tests.csproj
```

## Intégration continue
Le workflow [`.NET API`](../.github/workflows/dotnet-desktop.yml) se déclenche sur les push et pull requests vers `main`. Il restaure les dépendances, compile l'API, exécute les tests unitaires et publie l'API en `Debug` et `Release`. Chaque configuration produit un artefact `ProductCatalog.Api-Debug` ou `ProductCatalog.Api-Release`, téléchargeable dans GitHub Actions. Aucun certificat Windows ni SQL Server n'est nécessaire pour ces tests ; ce workflow ne déploie pas l'API.

## Exemples HTTP
```bash
curl -X POST http://localhost:5080/api/products -H 'Content-Type: application/json' -d '{"name":"Clavier","price":49.90,"stock":10}'
curl http://localhost:5080/api/products
curl http://localhost:5080/api/products/1
curl -X PUT http://localhost:5080/api/products/1 -H 'Content-Type: application/json' -d '{"name":"Clavier mécanique","price":69.90,"stock":8}'
curl -X DELETE http://localhost:5080/api/products/1
```

## Pour la présentation
1. Montrer les références `.csproj` et la règle des dépendances.
2. Montrer les validations dans `Domain/Product.cs`.
3. Montrer le port `Application/IProductRepository.cs` et le cas d'utilisation `ProductService`.
4. Montrer l'adaptateur `Infrastructure/EfProductRepository.cs` et la configuration DI.
5. Démontrer les cinq endpoints dans Swagger, puis les tests du Domain.

**Note :** ce projet est une démonstration, sans authentification API, pagination ni durcissement production.
