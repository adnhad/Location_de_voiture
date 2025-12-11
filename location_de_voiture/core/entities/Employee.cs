namespace location_de_voiture.models;

public class Employee
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Prenom { get; set; }
    public string Nom { get; set; }
    public string Phone { get; set; }
    public string Position { get; set; }
    public decimal Salaire { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public User User { get; set; }
}