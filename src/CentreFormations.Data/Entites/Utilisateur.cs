using Microsoft.AspNetCore.Identity;

namespace CentreFormations.Data.Entites;

public class Utilisateur : IdentityUser
{
    public required string Nom { get; set; }
    public required string Prenom { get; set; }
}