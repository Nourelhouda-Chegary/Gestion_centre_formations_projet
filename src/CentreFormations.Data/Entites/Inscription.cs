namespace CentreFormations.Data.Entites;

public enum EtatInscription
{
    EnAttente,
    Validee,
    Refusee
}

public class Inscription
{
    public int Id { get; set; }
    public DateTime DateDemande { get; set; } = DateTime.UtcNow;
    public EtatInscription Etat { get; set; } = EtatInscription.EnAttente;
    public string? MotifRefus { get; set; }


    public required string CandidatId { get; set; }
    public Utilisateur Candidat { get; set; } = null!;

    public int FormationId { get; set; }
    public Formation Formation { get; set; } = null!;

    public int? SessionId { get; set; }
    public SessionFormation? Session { get; set; }
}