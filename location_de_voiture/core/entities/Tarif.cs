namespace location_de_voiture.models;

public class Tarif
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public decimal tarif_journalier { get; set; }
    public decimal tarif_hebdo { get; set; }
    public decimal tarif_mensuelle { get; set; }
    public decimal DepositAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Vehicule Vehicle { get; set; }
}