using location_de_voiture.enums;

namespace location_de_voiture.models;

public class Vehicule
{
    public int Id { get; set; }
    public int VehicleTypeId { get; set; }
    public string marque { get; set; }
    public string Modele { get; set; }
    public int annee { get; set; }
    public string Numero_enregistrement { get; set; }
    public string Couleur { get; set; }
    public int kilometrage  { get; set; }
    public string FuelType { get; set; }
    public int capacite  { get; set; }
    public status_vehicule Status { get; set; }
    public string ImagePath { get; set; }
    public DateTime? derniere_Maintenance { get; set; }
    public DateTime? prochaine_MaintenanceDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public Type_Vehicule Type { get; set; }
    public ICollection<Location> Locations { get; set; }
    public ICollection<Tarif> Tarifs { get; set; }
    public ICollection<Alert> Alerts { get; set; }
}