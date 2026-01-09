namespace SCOLARITEWEB.Models;

public class AnneeScolaire
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Libelle { get; set; }
    public StatutAnnee Statut { get; set; }
}
