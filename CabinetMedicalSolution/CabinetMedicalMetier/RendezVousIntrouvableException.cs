namespace CabinetMedicalMetier;

/// <summary>Levée quand aucun rendez-vous ne porte le numéro demandé.</summary>
public class RendezVousIntrouvableException : Exception
{
    public RendezVousIntrouvableException(int numRdv)
        : base($"Le rendez-vous n°{numRdv} est introuvable.")
    {
    }
}
