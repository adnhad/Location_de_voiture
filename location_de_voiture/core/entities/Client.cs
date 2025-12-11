namespace location_de_voiture.models;

public class Client
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string Prenom { get; set; }
    public string Nom { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Addresse { get; set; }
    public string Ville { get; set; }
    public string CodePostal { get; set; }
    public string Numero_du_permis { get; set; }
    public DateTime Date_expiration_permis { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public User User { get; set; }
    public ICollection<Location> Locations { get; set; } 
}