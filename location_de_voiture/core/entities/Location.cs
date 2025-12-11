using location_de_voiture.enums;

namespace location_de_voiture.models;

public class Location
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int VehiculeId { get; set; }
    public DateTime date_debut { get; set; }
    public DateTime date_fin { get; set; }
    public DateTime? date_retour { get; set; }
    public decimal montant_total { get; set; }
    public decimal montant_depose { get; set; }
    public status_location Status { get; set; }
    public string PickupLocation { get; set; }
    public string location_retour { get; set; }
    public string QrCode { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Client Client { get; set; }
    public Vehicule Vehicule { get; set; }
    public ICollection<Paiment> Payments { get; set; }
}