namespace CentreFormations.Data.Entites;

public class SessionFormation
{
    public int Id { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public int Capacite { get; set; }

    public int FormationId { get; set; }
    public Formation Formation { get; set; } = null!;

    public required string FormateurId { get; set; }
    public Utilisateur Formateur { get; set; } = null!;

    public List<Inscription> Inscriptions { get; set; } = [];

}