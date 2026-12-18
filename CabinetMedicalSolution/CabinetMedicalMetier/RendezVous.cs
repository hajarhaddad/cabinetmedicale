namespace CabinetMedicalMetier;

/// <summary>Un rendez-vous entre un patient et un médecin.</summary>
public class RendezVous
{
    /// <summary>Attribut statique : nombre total de rendez-vous créés depuis le démarrage.</summary>
    public static int NbrRendezVous { get; set; }

    public int Num { get; set; }
    public Patient Patient { get; set; }
    public Medecin Medecin { get; set; }

    /// <summary>Date saisie sous forme de texte (ex. "2026-12-14").</summary>
    public string Date { get; set; }

    /// <summary>Créneau horaire (ex. "09:00").</summary>
    public string Creneau { get; set; }

    public StatutRdv Statut { get; set; }

    /// <summary>Constructeur sans paramètre : incrémente le compteur statique.</summary>
    public RendezVous()
    {
        NbrRendezVous++;
        Num = NbrRendezVous;
        Statut = StatutRdv.EnAttente;
    }

    public RendezVous(Patient patient, Medecin medecin, string date, string creneau,
                      StatutRdv statut = StatutRdv.EnAttente) : this()
    {
        Patient = patient;
        Medecin = medecin;
        Date = date;
        Creneau = creneau;
        Statut = statut;
    }

    /// <summary>Expression switch (=>) : libellé affiché pour chaque statut.</summary>
    public static string LibelleStatut(StatutRdv statut) => statut switch
    {
        StatutRdv.EnAttente => "En attente",
        StatutRdv.Confirme => "Confirmé",
        StatutRdv.Annule => "Annulé",
        StatutRdv.Termine => "Terminé",
        _ => "Inconnu"
    };

    public string StatutLibelle => LibelleStatut(Statut);

    /// <summary>
    /// Déconstruction : var (patient, medecin, date, creneau) = rendezVous;
    /// </summary>
    public void Deconstruct(out Patient patient, out Medecin medecin, out string date, out string creneau)
    {
        patient = Patient;
        medecin = Medecin;
        date = Date;
        creneau = Creneau;
    }

    public override string ToString()
    {
        return $"RDV n°{Num} - {Patient?.NomComplet ?? "?"} avec {Medecin?.ToString() ?? "?"} le {Date} à {Creneau} ({StatutLibelle})";
    }
}
