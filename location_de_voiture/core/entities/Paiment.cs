using location_de_voiture.enums;

namespace location_de_voiture.models;

public class Paiment
{
    public int Id { get; set; }
    public int locationId { get; set; }
    public decimal montant { get; set; }
    public DateTime PaymentDate { get; set; }
    public string method_paiment { get; set; }
    public status_paiment Status { get; set; }
    public string TransactionReference { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Location Rental { get; set; }
}