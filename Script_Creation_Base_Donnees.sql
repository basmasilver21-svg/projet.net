-- =============================================
-- Script de Création de la Base de Données
-- Système de Gestion de Produits
-- Version: 1.0
-- Date: 2025-01-01
-- =============================================

-- Création de la base de données
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'GestionProduitsDB')
BEGIN
    ALTER DATABASE GestionProduitsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE GestionProduitsDB;
END
GO

CREATE DATABASE GestionProduitsDB;
GO

USE GestionProduitsDB;
GO

-- =============================================
-- TABLES ASP.NET CORE IDENTITY
-- =============================================

-- Table des utilisateurs
CREATE TABLE [dbo].[AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset(7) NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

-- Table des rôles
CREATE TABLE [dbo].[AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

-- Table des rôles utilisateurs
CREATE TABLE [dbo].[AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- Table des claims utilisateurs
CREATE TABLE [dbo].[AspNetUserClaims] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- Table des claims de rôles
CREATE TABLE [dbo].[AspNetRoleClaims] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

-- Table des logins utilisateurs
CREATE TABLE [dbo].[AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- Table des tokens utilisateurs
CREATE TABLE [dbo].[AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- =============================================
-- TABLES MÉTIER
-- =============================================

-- Table des Catégories
CREATE TABLE [dbo].[Categories] (
    [CategorieId] int IDENTITY(1,1) NOT NULL,
    [NomCategorie] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategorieId])
);
GO

-- Table des Fournisseurs
CREATE TABLE [dbo].[Fournisseurs] (
    [FournisseurId] int IDENTITY(1,1) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    [Adresse] nvarchar(200) NOT NULL,
    [Telephone] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Fournisseurs] PRIMARY KEY ([FournisseurId])
);
GO

-- Table des Produits
CREATE TABLE [dbo].[Products] (
    [ProductId] int IDENTITY(1,1) NOT NULL,
    [Nom] nvarchar(80) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Prix] decimal(18,2) NOT NULL,
    [Quantite] int NOT NULL,
    [Categorie] nvarchar(max) NOT NULL,
    [ImageFileName] nvarchar(max) NULL,
    [DateAjout] datetime2 NOT NULL DEFAULT GETDATE(),
    [FournisseurId] int NULL,
    [CategorieId] int NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
    CONSTRAINT [FK_Products_Fournisseurs_FournisseurId] FOREIGN KEY ([FournisseurId]) REFERENCES [Fournisseurs] ([FournisseurId]) ON DELETE SET NULL,
    CONSTRAINT [FK_Products_Categories_CategorieId] FOREIGN KEY ([CategorieId]) REFERENCES [Categories] ([CategorieId]) ON DELETE SET NULL
);
GO

-- Table des Commandes
CREATE TABLE [dbo].[Commandes] (
    [CommandeId] int IDENTITY(1,1) NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    [NumeroCommande] nvarchar(max) NOT NULL,
    [DateCommande] datetime2 NOT NULL DEFAULT GETDATE(),
    [NomComplet] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Adresse] nvarchar(200) NOT NULL,
    [Telephone] nvarchar(20) NOT NULL,
    [Ville] nvarchar(50) NOT NULL,
    [CodePostal] nvarchar(10) NOT NULL,
    [Notes] nvarchar(500) NOT NULL,
    [Statut] int NOT NULL DEFAULT 0, -- 0=EnAttente, 1=Confirmee, 2=Expedition, 3=Livree, 4=Annulee
    [Total] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Commandes] PRIMARY KEY ([CommandeId]),
    CONSTRAINT [FK_Commandes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

-- Table des Articles de Commande
CREATE TABLE [dbo].[CommandeItems] (
    [CommandeItemId] int IDENTITY(1,1) NOT NULL,
    [CommandeId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantite] int NOT NULL,
    [Prix] decimal(18,2) NOT NULL,
    [Nom] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_CommandeItems] PRIMARY KEY ([CommandeItemId]),
    CONSTRAINT [FK_CommandeItems_Commandes_CommandeId] FOREIGN KEY ([CommandeId]) REFERENCES [Commandes] ([CommandeId]) ON DELETE CASCADE,
    CONSTRAINT [FK_CommandeItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE RESTRICT
);
GO

-- =============================================
-- INDEX ET CONTRAINTES
-- =============================================

-- Index unique sur le nom du fournisseur
CREATE UNIQUE INDEX [IX_Fournisseurs_Nom] ON [Fournisseurs] ([Nom]);
GO

-- Index sur les clés étrangères
CREATE INDEX [IX_Products_FournisseurId] ON [Products] ([FournisseurId]);
GO

CREATE INDEX [IX_Products_CategorieId] ON [Products] ([CategorieId]);
GO

CREATE INDEX [IX_Commandes_UserId] ON [Commandes] ([UserId]);
GO

CREATE INDEX [IX_CommandeItems_CommandeId] ON [CommandeItems] ([CommandeId]);
GO

CREATE INDEX [IX_CommandeItems_ProductId] ON [CommandeItems] ([ProductId]);
GO

-- Index sur les tables Identity
CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

-- =============================================
-- DONNÉES DE TEST
-- =============================================

-- Insertion de catégories de test
INSERT INTO [Categories] ([NomCategorie], [Description]) VALUES
('Électronique', 'Appareils électroniques et gadgets'),
('Vêtements', 'Vêtements pour hommes et femmes'),
('Maison & Jardin', 'Articles pour la maison et le jardin'),
('Sports & Loisirs', 'Équipements sportifs et de loisirs'),
('Livres', 'Livres et publications');
GO

-- Insertion de fournisseurs de test
INSERT INTO [Fournisseurs] ([Nom], [Adresse], [Telephone], [Email]) VALUES
('TechSupplier SA', '123 Rue de la Technologie, 75001 Paris', '01.23.45.67.89', 'contact@techsupplier.fr'),
('Fashion World', '456 Avenue de la Mode, 69000 Lyon', '04.78.90.12.34', 'info@fashionworld.fr'),
('HomeGarden Pro', '789 Boulevard du Jardin, 13000 Marseille', '04.91.23.45.67', 'vente@homegarden.fr'),
('SportMax', '321 Rue du Sport, 31000 Toulouse', '05.61.78.90.12', 'commande@sportmax.fr'),
('Librairie Moderne', '654 Place des Livres, 44000 Nantes', '02.40.12.34.56', 'contact@librairie-moderne.fr');
GO

-- Insertion de produits de test
INSERT INTO [Products] ([Nom], [Description], [Prix], [Quantite], [Categorie], [FournisseurId], [DateAjout]) VALUES
('Smartphone Galaxy S24', 'Smartphone dernière génération avec écran AMOLED', 899.99, 50, 'Électronique', 1, GETDATE()),
('Laptop Dell XPS 13', 'Ordinateur portable ultra-léger 13 pouces', 1299.99, 25, 'Électronique', 1, GETDATE()),
('T-shirt Coton Bio', 'T-shirt 100% coton biologique, plusieurs couleurs', 29.99, 100, 'Vêtements', 2, GETDATE()),
('Jean Slim Fit', 'Jean coupe slim, denim de qualité premium', 79.99, 75, 'Vêtements', 2, GETDATE()),
('Aspirateur Robot', 'Aspirateur robot intelligent avec navigation laser', 399.99, 30, 'Maison & Jardin', 3, GETDATE()),
('Raquette Tennis Pro', 'Raquette de tennis professionnelle, poids 300g', 149.99, 40, 'Sports & Loisirs', 4, GETDATE()),
('Livre Programmation C#', 'Guide complet pour apprendre C# et .NET', 45.99, 60, 'Livres', 5, GETDATE()),
('Casque Audio Bluetooth', 'Casque sans fil avec réduction de bruit active', 199.99, 35, 'Électronique', 1, GETDATE());
GO

-- =============================================
-- VUES UTILES
-- =============================================

-- Vue des produits avec informations fournisseur
CREATE VIEW [dbo].[VueProduitsComplets] AS
SELECT 
    p.[ProductId],
    p.[Nom] AS [NomProduit],
    p.[Description],
    p.[Prix],
    p.[Quantite],
    p.[Categorie],
    p.[ImageFileName],
    p.[DateAjout],
    f.[Nom] AS [NomFournisseur],
    f.[Email] AS [EmailFournisseur],
    f.[Telephone] AS [TelephoneFournisseur]
FROM [Products] p
LEFT JOIN [Fournisseurs] f ON p.[FournisseurId] = f.[FournisseurId];
GO

-- Vue des commandes avec détails utilisateur
CREATE VIEW [dbo].[VueCommandesCompletes] AS
SELECT 
    c.[CommandeId],
    c.[NumeroCommande],
    c.[DateCommande],
    c.[NomComplet],
    c.[Email],
    c.[Adresse],
    c.[Ville],
    c.[Total],
    c.[Statut],
    u.[UserName],
    COUNT(ci.[CommandeItemId]) AS [NombreArticles]
FROM [Commandes] c
INNER JOIN [AspNetUsers] u ON c.[UserId] = u.[Id]
LEFT JOIN [CommandeItems] ci ON c.[CommandeId] = ci.[CommandeId]
GROUP BY c.[CommandeId], c.[NumeroCommande], c.[DateCommande], c.[NomComplet], 
         c.[Email], c.[Adresse], c.[Ville], c.[Total], c.[Statut], u.[UserName];
GO

-- =============================================
-- PROCÉDURES STOCKÉES UTILES
-- =============================================

-- Procédure pour obtenir les statistiques des ventes
CREATE PROCEDURE [dbo].[GetStatistiquesVentes]
    @DateDebut datetime2 = NULL,
    @DateFin datetime2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @DateDebut IS NULL SET @DateDebut = DATEADD(MONTH, -1, GETDATE());
    IF @DateFin IS NULL SET @DateFin = GETDATE();
    
    SELECT 
        COUNT(*) AS [NombreCommandes],
        SUM([Total]) AS [ChiffresAffaires],
        AVG([Total]) AS [PanierMoyen],
        COUNT(DISTINCT [UserId]) AS [NombreClients]
    FROM [Commandes]
    WHERE [DateCommande] BETWEEN @DateDebut AND @DateFin
    AND [Statut] != 4; -- Exclure les commandes annulées
END
GO

-- Procédure pour obtenir les produits les plus vendus
CREATE PROCEDURE [dbo].[GetProduitsLesPlusVendus]
    @Top int = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@Top)
        p.[ProductId],
        p.[Nom],
        SUM(ci.[Quantite]) AS [QuantiteVendue],
        SUM(ci.[Prix] * ci.[Quantite]) AS [ChiffresAffaires]
    FROM [Products] p
    INNER JOIN [CommandeItems] ci ON p.[ProductId] = ci.[ProductId]
    INNER JOIN [Commandes] c ON ci.[CommandeId] = c.[CommandeId]
    WHERE c.[Statut] != 4 -- Exclure les commandes annulées
    GROUP BY p.[ProductId], p.[Nom]
    ORDER BY SUM(ci.[Quantite]) DESC;
END
GO

-- =============================================
-- TRIGGERS
-- =============================================

-- Trigger pour mettre à jour le stock après une commande
CREATE TRIGGER [dbo].[TR_UpdateStock_AfterCommandeItem]
ON [dbo].[CommandeItems]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE p
    SET [Quantite] = p.[Quantite] - i.[Quantite]
    FROM [Products] p
    INNER JOIN inserted i ON p.[ProductId] = i.[ProductId];
END
GO

PRINT 'Base de données GestionProduitsDB créée avec succès !';
PRINT 'Tables créées : AspNetUsers, AspNetRoles, Categories, Fournisseurs, Products, Commandes, CommandeItems';
PRINT 'Données de test insérées : 5 catégories, 5 fournisseurs, 8 produits';
PRINT 'Vues créées : VueProduitsComplets, VueCommandesCompletes';
PRINT 'Procédures stockées créées : GetStatistiquesVentes, GetProduitsLesPlusVendus';
PRINT 'Trigger créé : TR_UpdateStock_AfterCommandeItem';
GO