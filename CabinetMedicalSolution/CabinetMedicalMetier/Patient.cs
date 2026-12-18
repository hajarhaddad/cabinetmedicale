namespace CabinetMedicalMetier;

/// <summary>Un patient du cabinet.</summary>
public class Patient : Personne
{
    public string Telephone { get; set; }

    /// <summary>Âge facultatif (type nullable).</summary>
    public int? Age { get; set; }

    /// <summary>Assuré ? true / false / null si l'information est inconnue.</summary>
    public bool? Assure { get; set; }

    public Patient() : base()
    {
    }

    public Patient(int num, string nom, string prenom, string telephone = null, int? age = null, bool? assure = null)
        : base(num, nom, prenom)
    {
        Telephone = telephone;
        if (string.IsNullOrWhiteSpace(Telephone))
        {
            Telephone = null;
        }
        Telephone ??= "Non renseigné"; // affecte la valeur seulement si Telephone est null
        Age = age;
        Assure = assure;
    }

    public override string AfficherDetails()
    {
        string age = Age.HasValue ? $"{Age.Value} ans" : "âge inconnu";
        string assurance = Assure.HasValue
            ? (Assure.Value ? "assuré" : "non assuré")
            : "assurance inconnue";
        return $"Patient {FormaterIdentite()} - {age} - {assurance} - Tél : {Telephone ?? "Non renseigné"}";
    }
}
