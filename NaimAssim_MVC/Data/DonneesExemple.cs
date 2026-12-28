using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Data;

// Prépare la base au démarrage et ajoute des produits d'exemple si elle est vide
public static class DonneesExemple
{
    public static void Ajouter(AppDbContext context)
    {
        // Crée la base et les tables si elles n'existent pas (comme Update-Database)
        context.Database.Migrate();

        // S'il y a déjà des produits, on ne touche à rien
        if (context.Produits.Any()) return;

        // Catégories
        var informatique = new Categorie { Nom = "Informatique", Description = "Matériel informatique" };
        var peripheriques = new Categorie { Nom = "Périphériques", Description = "Souris, claviers, casques, webcams" };
        var stockage = new Categorie { Nom = "Stockage", Description = "SSD, disques durs, clés USB" };
        var impression = new Categorie { Nom = "Impression", Description = "Imprimantes et cartouches" };

        // Fournisseurs
        var disway = new Fournisseur { Nom = "Disway", Adresse = "Casablanca" };
        var hp = new Fournisseur { Nom = "HP" };
        var logitech = new Fournisseur { Nom = "Logitech" };
        var samsung = new Fournisseur { Nom = "Samsung" };

        // Produits : EF ajoute aussi la catégorie et le fournisseur liés
        context.Produits.AddRange(
            Produit("P001", "Souris sans fil USB", 150.50m, 9, peripheriques, disway),
            Produit("P002", "Clavier", 250m, 13, peripheriques, disway),
            Produit("P003", "Ecran 24 pouces", 1200m, 10, informatique, disway),
            Produit("P004", "Ordinateur portable HP 15", 5500m, 8, informatique, hp),
            Produit("P005", "Imprimante HP LaserJet", 1900m, 3, impression, hp),
            Produit("P006", "SSD Samsung 1 To", 950m, 25, stockage, samsung),
            Produit("P007", "Casque Logitech H390", 450m, 15, peripheriques, logitech),
            Produit("P008", "Webcam Logitech C270", 350m, 12, peripheriques, logitech),
            Produit("P009", "Clé USB Samsung 64 Go", 120m, 40, stockage, samsung));

        // Tout est enregistré en une seule fois dans SQL Server
        context.SaveChanges();
    }

    // Petite méthode pour ne pas répéter les noms des propriétés
    private static Produit Produit(string reference, string nom, decimal prix, int stock,
        Categorie categorie, Fournisseur fournisseur) => new()
    {
        Reference = reference,
        Nom = nom,
        PrixUnitaire = prix,
        QuantiteStock = stock,
        Categorie = categorie,
        Fournisseur = fournisseur
    };
}
