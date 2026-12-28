using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.ViewModels;

public class DashboardViewModel
{
    public int NombreProduits { get; set; }
    public int NombreClients { get; set; }
    public int NombreCommandes { get; set; }
    public decimal ChiffreAffaires { get; set; }
    public List<Produit> StockFaible { get; set; } = new();
    public List<Commande> DernieresCommandes { get; set; } = new();
}
