namespace CabinetMedicalMetier;

/// <summary>Secrétaire du cabinet : classe scellée, on ne peut plus en hériter.</summary>
public sealed class Secretaire : Personne
{
    public string Poste { get; set; }

    public Secretaire() : base()
    {
        Poste = "Accueil";
    }

    public Secretaire(int num, string nom, string prenom, string poste = "Accueil")
        : base(num, nom, prenom)
    {
        Poste = poste;
    }

    public override string AfficherDetails()
    {
        return $"Secrétaire {FormaterIdentite()} - poste : {Poste}";
    }
}
