namespace CabinetMedicalMetier;

/// <summary>Statut d'un rendez-vous (Chapitre 3 : énumérations).</summary>
public enum StatutRdv
{
    EnAttente,
    Confirme,
    Annule,
    Termine
}

/// <summary>Spécialité d'un médecin du cabinet.</summary>
public enum Specialite
{
    Generaliste,
    Dentiste,
    Cardiologue,
    Pediatre
}
