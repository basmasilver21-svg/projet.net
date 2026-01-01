# Documentation de la Base de Données - Système de Gestion de Produits

## Vue d'ensemble
Ce projet utilise **ASP.NET Core 8.0** avec **Entity Framework Core** et **SQL Server** pour gérer un système de gestion de produits avec commandes et authentification.

## Architecture de la Base de Données

### Tables Principales

#### 1. **AspNetUsers** (Table Identity)
Table générée automatiquement par ASP.NET Core Identity pour la gestion des utilisateurs.
- **Id** (string, PK) - Identifiant unique de l'utilisateur
- **UserName** (string) - Nom d'utilisateur
- **Email** (string) - Adresse email
- **PasswordHash** (string) - Mot de passe hashé
- Autres champs standard d'Identity

#### 2. **Products** (Produits)
```sql
CREATE TABLE Products (
    ProductId int IDENTITY(1,1) PRIMARY KEY,
    Nom nvarchar(80) NOT NULL,
    Description nvarchar(max),
    Prix decimal(18,2) NOT NULL,
    Quantite int NOT NULL,
    Categorie nvarchar(max) NOT NULL,
    ImageFileName nvarchar(max),
    DateAjout datetime2 NOT NULL DEFAULT GETDATE(),
    FournisseurId int,
    FOREIGN KEY (FournisseurId) REFERENCES Fournisseurs(FournisseurId) ON DELETE SET NULL
);
```

**Propriétés :**
- **ProductId** : Clé primaire auto-incrémentée
- **Nom** : Nom du produit (max 80 caractères)
- **Description** : Description détaillée
- **Prix** : Prix en décimal (18,2)
- **Quantite** : Quantité en stock
- **Categorie** : Catégorie du produit (string)
- **ImageFileName** : Nom du fichier image
- **DateAjout** : Date d'ajout automatique
- **FournisseurId** : Référence vers le fournisseur (nullable)

#### 3. **Fournisseurs** (Fournisseurs)
```sql
CREATE TABLE Fournisseurs (
    FournisseurId int IDENTITY(1,1) PRIMARY KEY,
    Nom nvarchar(100) NOT NULL UNIQUE,
    Adresse nvarchar(200),
    Telephone nvarchar(max),
    Email nvarchar(max)
);
```

**Propriétés :**
- **FournisseurId** : Clé primaire auto-incrémentée
- **Nom** : Nom unique du fournisseur (max 100 caractères)
- **Adresse** : Adresse du fournisseur (max 200 caractères)
- **Telephone** : Numéro de téléphone
- **Email** : Adresse email

#### 4. **Categories** (Catégories)
```sql
CREATE TABLE Categories (
    CategorieId int IDENTITY(1,1) PRIMARY KEY,
    NomCategorie nvarchar(max) NOT NULL,
    Description nvarchar(max)
);
```

**Propriétés :**
- **CategorieId** : Clé primaire auto-incrémentée
- **NomCategorie** : Nom de la catégorie
- **Description** : Description de la catégorie

#### 5. **Commandes** (Commandes)
```sql
CREATE TABLE Commandes (
    CommandeId int IDENTITY(1,1) PRIMARY KEY,
    UserId nvarchar(450) NOT NULL,
    NumeroCommande nvarchar(max) NOT NULL,
    DateCommande datetime2 NOT NULL,
    NomComplet nvarchar(100) NOT NULL,
    Email nvarchar(100) NOT NULL,
    Adresse nvarchar(200) NOT NULL,
    Telephone nvarchar(20),
    Ville nvarchar(50),
    CodePostal nvarchar(10),
    Notes nvarchar(500),
    Statut int NOT NULL,
    Total decimal(18,2) NOT NULL,
    FOREIGN KEY (UserId) REFERENCES AspNetUsers(Id)
);
```

**Propriétés :**
- **CommandeId** : Clé primaire auto-incrémentée
- **UserId** : Référence vers l'utilisateur
- **NumeroCommande** : Numéro unique de commande généré automatiquement
- **DateCommande** : Date et heure de la commande
- **NomComplet** : Nom complet du client
- **Email** : Email du client
- **Adresse** : Adresse de livraison
- **Telephone** : Téléphone du client
- **Ville** : Ville de livraison
- **CodePostal** : Code postal
- **Notes** : Notes additionnelles
- **Statut** : Statut de la commande (enum converti en int)
- **Total** : Montant total de la commande

**Statuts de Commande :**
```csharp
public enum StatutCommande
{
    EnAttente = 0,    // En attente
    Confirmee = 1,    // Confirmée
    Expedition = 2,   // En cours d'expédition
    Livree = 3,       // Livrée
    Annulee = 4       // Annulée
}
```

#### 6. **CommandeItems** (Articles de Commande)
```sql
CREATE TABLE CommandeItems (
    CommandeItemId int IDENTITY(1,1) PRIMARY KEY,
    CommandeId int NOT NULL,
    ProductId int NOT NULL,
    Quantite int NOT NULL,
    Prix decimal(18,2) NOT NULL,
    Nom nvarchar(100) NOT NULL,
    FOREIGN KEY (CommandeId) REFERENCES Commandes(CommandeId) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId) ON DELETE RESTRICT
);
```

**Propriétés :**
- **CommandeItemId** : Clé primaire auto-incrémentée
- **CommandeId** : Référence vers la commande
- **ProductId** : Référence vers le produit
- **Quantite** : Quantité commandée
- **Prix** : Prix unitaire au moment de la commande
- **Nom** : Nom du produit au moment de la commande

## Relations entre Tables

### Relations Principales
1. **Fournisseurs → Products** : Un-à-Plusieurs (1:N)
   - Un fournisseur peut avoir plusieurs produits
   - Un produit peut avoir un seul fournisseur (ou aucun)

2. **AspNetUsers → Commandes** : Un-à-Plusieurs (1:N)
   - Un utilisateur peut avoir plusieurs commandes
   - Une commande appartient à un seul utilisateur

3. **Commandes → CommandeItems** : Un-à-Plusieurs (1:N)
   - Une commande peut avoir plusieurs articles
   - Un article appartient à une seule commande

4. **Products → CommandeItems** : Un-à-Plusieurs (1:N)
   - Un produit peut être dans plusieurs commandes
   - Un article de commande référence un seul produit

### Contraintes de Suppression
- **Fournisseur supprimé** : Les produits associés ont leur FournisseurId mis à NULL
- **Commande supprimée** : Tous les CommandeItems associés sont supprimés (CASCADE)
- **Produit supprimé** : Les CommandeItems associés sont protégés (RESTRICT)

## Modèles Non-Persistés (Session/Mémoire)

### Panier (Session)
Le panier n'est pas stocké en base de données mais en session :
```csharp
public class Panier
{
    public List<PanierItem> Items { get; set; }
    public int TotalItems { get; }
    public decimal TotalPrix { get; }
}

public class PanierItem
{
    public int ProductId { get; set; }
    public string Nom { get; set; }
    public decimal Prix { get; set; }
    public int Quantite { get; set; }
    public string ImageUrl { get; set; }
    public decimal Total { get; }
}
```

## Configuration Entity Framework

### ApplicationDbContext
- Hérite de `IdentityDbContext` pour l'authentification
- Configure les relations et contraintes
- Définit les types de données précis (decimal(18,2))
- Gère la conversion des enums

### Migrations Importantes
- **InitialCreate** : Création des tables de base
- **AddFournisseurTable** : Ajout de la table Fournisseurs
- **AddImageFileNameColumn** : Ajout de la gestion d'images
- **AddCommandeTables** : Ajout du système de commandes
- **FixRelationships** : Correction des relations entre tables

## Sécurité et Bonnes Pratiques

### Validation des Données
- Annotations de validation sur tous les modèles
- Contraintes de longueur et de format
- Validation des emails et téléphones

### Gestion des Images
- Stockage des noms de fichiers uniquement
- Images stockées dans `/wwwroot/uploads/products/`
- Validation des types de fichiers

### Authentification
- Utilisation d'ASP.NET Core Identity
- Gestion des rôles et permissions
- Protection des données utilisateur

## Performances

### Index
- Index unique sur `Fournisseurs.Nom`
- Index automatiques sur les clés étrangères
- Index sur `UserId` dans la table Commandes

### Optimisations
- Propriétés calculées non mappées
- Lazy loading pour les relations
- Pagination recommandée pour les listes

## Utilisation Recommandée

### Pour ajouter un nouveau produit :
1. Créer l'objet Product
2. Assigner un FournisseurId (optionnel)
3. Uploader l'image et stocker le nom de fichier
4. Sauvegarder via le contexte

### Pour créer une commande :
1. Récupérer les items du panier (session)
2. Créer l'objet Commande avec les informations client
3. Créer les CommandeItems associés
4. Calculer le total
5. Sauvegarder la commande complète

Cette architecture permet une gestion complète d'un système e-commerce avec produits, fournisseurs, commandes et authentification utilisateur.