namespace CabinetMedicalMetier;

/// <summary>Un médecin du cabinet.</summary>
public class Medecin : Personne
{
    public Specialite Specialite { get; set; }

    /// <summary>Tarif de la consultation en dirhams.</summary>
    public double TarifConsultation { get; set; }

    public Medecin() : base()
    {
    }

    public Medecin(int num, string nom, string prenom, Specialite specialite, double tarifConsultation = 200)
        : base(num, nom, prenom)
    {
        Specialite = specialite;
        TarifConsultation = tarifConsultation;
    }

    /// <summary>Libellé français de la spécialité du médecin.</summary>
    public string SpecialiteLibelle => ObtenirLibelleSpecialite(Specialite);

    /// <summary>Expression switch (=>) pour afficher un libellé lisible.</summary>
    public static string ObtenirLibelleSpecialite(Specialite specialite) => specialite switch
    {
        Specialite.Generaliste => "Généraliste",
        Specialite.Dentiste => "Dentiste",
        Specialite.Cardiologue => "Cardiologue",
        Specialite.Pediatre => "Pédiatre",
        _ => "Inconnue"
    };

    public override string AfficherDetails()
    {
        return $"Dr {FormaterIdentite()} - {SpecialiteLibelle} - consultation : {TarifConsultation:0} DH";
    }

    public override string ToString()
    {
        return $"Dr {Prenom} {Nom} ({SpecialiteLibelle})";
    }
}
