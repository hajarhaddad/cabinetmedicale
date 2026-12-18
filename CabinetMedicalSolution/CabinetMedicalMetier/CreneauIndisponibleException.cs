namespace CabinetMedicalMetier;

/// <summary>Levée quand un médecin a déjà un rendez-vous sur le créneau demandé.</summary>
public class CreneauIndisponibleException : Exception
{
    public CreneauIndisponibleException(string nomMedecin, string date, string creneau)
        : base($"Le créneau du {date} à {creneau} est déjà réservé pour Dr {nomMedecin}. Choisissez une autre heure.")
    {
    }
}
