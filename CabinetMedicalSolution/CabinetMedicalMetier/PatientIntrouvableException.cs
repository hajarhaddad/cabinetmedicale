namespace CabinetMedicalMetier;

/// <summary>Levée quand aucun patient ne porte le numéro demandé.</summary>
public class PatientIntrouvableException : Exception
{
    public PatientIntrouvableException(int numPatient)
        : base($"Le patient n°{numPatient} est introuvable.")
    {
    }
}
