using location_de_voiture.enums;

namespace location_de_voiture.models;

public class Alert
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string type_alert { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public DateTime? date_completion { get; set; }
    public bool IsResolved { get; set; }
    public decimal? Cout { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Vehicule Vehicle { get; set; }
}