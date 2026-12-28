using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Chaque DbSet = une table
    public DbSet<Role> Roles { get; set; }
    public DbSet<Utilisateur> Utilisateurs { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Fournisseur> Fournisseurs { get; set; }
    public DbSet<Produit> Produits { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<LigneCommande> LignesCommande { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Valeurs uniques
        modelBuilder.Entity<Role>().HasIndex(r => r.Nom).IsUnique();
        modelBuilder.Entity<Utilisateur>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<Produit>().HasIndex(p => p.Reference).IsUnique();

        // Un produit apparaît une seule fois par commande
        modelBuilder.Entity<LigneCommande>()
            .HasIndex(l => new { l.CommandeId, l.ProduitId }).IsUnique();

        // Précision des prix
        modelBuilder.Entity<Produit>().Property(p => p.PrixUnitaire).HasPrecision(18, 2);
        modelBuilder.Entity<LigneCommande>().Property(l => l.PrixUnitaire).HasPrecision(18, 2);

        // Relations 1-N : Restrict empêche de supprimer un parent encore utilisé
        modelBuilder.Entity<Utilisateur>()
            .HasOne(u => u.Role).WithMany(r => r.Utilisateurs)
            .HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Produit>()
            .HasOne(p => p.Categorie).WithMany(c => c.Produits)
            .HasForeignKey(p => p.CategorieId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Produit>()
            .HasOne(p => p.Fournisseur).WithMany(f => f.Produits)
            .HasForeignKey(p => p.FournisseurId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Client).WithMany(c => c.Commandes)
            .HasForeignKey(c => c.ClientId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Commande>()
            .HasOne(c => c.Utilisateur).WithMany(u => u.Commandes)
            .HasForeignKey(c => c.UtilisateurId).OnDelete(DeleteBehavior.Restrict);

        // Relation N-N Commande / Produit via LigneCommande
        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Commande).WithMany(c => c.LignesCommande)
            .HasForeignKey(l => l.CommandeId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Produit).WithMany(p => p.LignesCommande)
            .HasForeignKey(l => l.ProduitId).OnDelete(DeleteBehavior.Restrict);

        // Les deux rôles de départ
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Nom = "Admin" },
            new Role { Id = 2, Nom = "Employe" });
    }
}
