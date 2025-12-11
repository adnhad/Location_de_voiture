namespace location_de_voiture.models;

public class Type_Vehicule
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<Vehicule> Vehicles { get; set; }
}