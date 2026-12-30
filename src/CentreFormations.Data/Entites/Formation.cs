namespace CentreFormations.Data.Entites;

public class Formation
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Intitule { get; set; }
    public required string Description { get; set; }
    public int DureeHeures { get; set; }
    public decimal Tarif { get; set; }

    public List<SessionFormation> Sessions { get; set; } = [];
}