# Gestion de Stock

Application web de gestion de stock développée avec ASP.NET Core MVC.
Projet de fin de module .NET, réalisé par **Assim NAIM**.

## Fonctionnalités

- Connexion et déconnexion, avec deux rôles : **Admin** et **Employé**
- Gestion des produits, catégories, fournisseurs et clients : liste, recherche, ajout, modification, suppression
- Commandes avec plusieurs produits
- Filtre des produits par catégorie, combiné avec la recherche
- Facture imprimable pour chaque commande
- Stock mis à jour automatiquement à chaque commande, avec refus si le stock est insuffisant
- Changement de mot de passe par chaque utilisateur
- Tableau de bord : nombre de produits, clients et commandes, chiffre d'affaires, produits en stock faible

### Droits d'accès

| Page | Admin | Employé |
|---|---|---|
| Tableau de bord | Oui | Oui |
| Produits, Clients, Commandes | Oui | Oui, sauf la suppression |
| Factures, changement de son mot de passe | Oui | Oui |
| Catégories, Fournisseurs | Oui | Non |
| Utilisateurs et rôles | Oui | Non |

## Technologies

- .NET 10, C#
- ASP.NET Core MVC (vues Razor)
- Entity Framework Core 10, avec migrations
- SQL Server (LocalDB)
- Bootstrap, Bootstrap Icons et police Barlow, inclus dans le projet

## Lancer le projet

### Prérequis

- Visual Studio 2026 avec la charge de travail **ASP.NET et développement web**
- SQL Server LocalDB, `(localdb)\MSSQLLocalDB`

### Étapes

1. Cloner le dépôt :

   ```
   git clone https://github.com/AssimNa/NaimAssim_Projet.git
   ```

2. Ouvrir `NaimAssim_Solution.slnx` dans Visual Studio.
3. Appuyer sur **F5**.

Au premier lancement, l'application crée la base `DB_NaimAssim` et ajoute des produits d'exemple.
Elle demande ensuite de créer le **premier compte administrateur** : aucun mot de passe n'est enregistré dans le code.

Les comptes Employé se créent ensuite dans la page **Utilisateurs**.

Pour utiliser un autre serveur SQL, modifier `DefaultConnection` dans `NaimAssim_MVC/appsettings.json`.

## Base de données

8 tables. La relation plusieurs-à-plusieurs entre `Commande` et `Produit` passe par `LigneCommande`.

```mermaid
erDiagram
    Role ||--o{ Utilisateur : possede
    Utilisateur ||--o{ Commande : enregistre
    Client ||--o{ Commande : passe
    Categorie ||--o{ Produit : contient
    Fournisseur ||--o{ Produit : fournit
    Commande ||--o{ LigneCommande : contient
    Produit ||--o{ LigneCommande : apparait
```

## Structure du projet

| Dossier | Contenu |
|---|---|
| `Controllers` | Traitement des requêtes |
| `Views` | Pages Razor |
| `Models` | Modèle de la page d'erreur |
| `Entity` | Entités du domaine |
| `Data` | `AppDbContext` et données d'exemple |
| `Services` | Gestion des utilisateurs, des commandes et du stock |
| `ViewModels` | Modèles des formulaires et du tableau de bord |
| `Migrations` | Historique de la base de données |
| `wwwroot` | CSS, JavaScript, polices et icônes |

## Sécurité

- Mots de passe enregistrés sous forme de hash
- Toutes les pages demandent une connexion, sauf la connexion elle-même et la création du premier compte
- Protection CSRF sur les formulaires
- Validation des formulaires côté navigateur et côté serveur
