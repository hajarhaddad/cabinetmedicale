namespace CabinetMedicalMetier;

/// <summary>
/// Classe abstraite de base : toute personne du cabinet (patient, médecin, secrétaire).
/// </summary>
public abstract class Personne
{
    // --- Propriétés ---
    public int Num { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }

    /// <summary>Prénom + nom, pratique pour l'affichage.</summary>
    public string NomComplet => $"{Prenom} {Nom}";

    // --- Constructeurs ---

    /// <summary>Constructeur sans paramètre.</summary>
    public Personne()
    {
    }

    /// <summary>Constructeur avec paramètres.</summary>
    public Personne(int num, string nom, string prenom)
    {
        Num = num;
        Nom = nom;
        Prenom = prenom;
    }

    // --- Méthodes ---

    /// <summary>
    /// Méthode protégée : visible seulement dans Personne et ses classes filles.
    /// Chaînage optionnel (?.) pour éviter une NullReferenceException si Nom est null.
    /// </summary>
    protected string FormaterIdentite()
    {
        return $"#{Num} {Prenom} {Nom?.ToUpper()}";
    }

    /// <summary>Méthode abstraite : chaque classe fille fournit sa propre description.</summary>
    public abstract string AfficherDetails();

    public override string ToString()
    {
        return $"{Num} - {Prenom} {Nom}";
    }

    /// <summary>
    /// Deux personnes sont égales si elles ont le même numéro et le même type
    /// (le patient n°1 n'est pas le médecin n°1). Utilise l'opérateur "is".
    /// </summary>
    public override bool Equals(object obj)
    {
        if (obj is Personne autre)
        {
            return Num == autre.Num && GetType() == autre.GetType();
        }
        return false;
    }

    public override int GetHashCode()
    {
        return Num;
    }
}
