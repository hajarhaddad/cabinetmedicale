namespace CabinetMedicalMetier;

/// <summary>
/// PARTIE 2 de la classe partielle Cabinet (binôme étudiant B) :
/// créneaux, rendez-vous, filtres (yield return) et statistiques.
/// </summary>
public partial class Cabinet
{
    private List<RendezVous> rendezVous = new List<RendezVous>();

    /// <summary>Créneaux horaires fixes d'une journée (tableau simple).</summary>
    private string[] creneaux = { "09:00", "10:00", "11:00", "14:00", "15:00", "16:00", "17:00" };

    public string[] Creneaux => creneaux;
    public List<RendezVous> ListeRendezVous => rendezVous;

    // ------------------------------------------------------------------
    // Prise de rendez-vous
    // ------------------------------------------------------------------

    public bool EstCreneauValide(string creneau)
    {
        foreach (string c in creneaux)
        {
            if (c == creneau)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>Un créneau est libre si le médecin n'a aucun rendez-vous non annulé à cette date/heure.</summary>
    public bool EstCreneauLibre(int numMedecin, string date, string creneau)
    {
        bool pris = rendezVous.Exists(r => r.Medecin.Num == numMedecin
                                        && r.Date == date
                                        && r.Creneau == creneau
                                        && r.Statut != StatutRdv.Annule);
        return !pris;
    }

    /// <summary>
    /// Crée un rendez-vous. Lève CreneauIndisponibleException si le créneau est pris,
    /// PatientIntrouvableException si le patient n'existe pas.
    /// </summary>
    public RendezVous PrendreRendezVous(int numPatient, int numMedecin, string date, string creneau,
                                        StatutRdv statut = StatutRdv.EnAttente)
    {
        if (string.IsNullOrWhiteSpace(date))
        {
            throw new ArgumentException("La date du rendez-vous est obligatoire.");
        }
        if (!EstCreneauValide(creneau))
        {
            throw new ArgumentException("Veuillez choisir un créneau horaire valide.");
        }

        Patient patient = ObtenirPatient(numPatient);
        Medecin medecin = TrouverMedecin(numMedecin);
        if (medecin == null)
        {
            throw new ArgumentException("Le médecin sélectionné est introuvable.");
        }

        if (!EstCreneauLibre(numMedecin, date, creneau))
        {
            throw new CreneauIndisponibleException(medecin.NomComplet, date, creneau);
        }

        RendezVous rdv = new RendezVous(patient, medecin, date, creneau, statut);
        rendezVous.Add(rdv);
        AjouterHistorique("Rendez-vous créé :", DecrireRendezVous(rdv));
        return rdv;
    }

    /// <summary>Utilise la déconstruction de RendezVous.</summary>
    public string DecrireRendezVous(RendezVous rdv)
    {
        var (patient, medecin, date, creneau) = rdv;
        return $"{patient?.NomComplet} avec Dr {medecin?.NomComplet}, le {date} à {creneau}";
    }

    // ------------------------------------------------------------------
    // Changements de statut
    // ------------------------------------------------------------------

    /// <summary>Recherche avec Find ; lève RendezVousIntrouvableException si absent.</summary>
    private RendezVous TrouverRendezVous(int numRdv)
    {
        RendezVous rdv = rendezVous.Find(r => r.Num == numRdv);
        if (rdv is null)
        {
            throw new RendezVousIntrouvableException(numRdv);
        }
        return rdv;
    }

    public void ConfirmerRendezVous(int numRdv)
    {
        RendezVous rdv = TrouverRendezVous(numRdv);
        if (rdv.Statut != StatutRdv.EnAttente)
        {
            throw new InvalidOperationException(
                $"Seul un rendez-vous en attente peut être confirmé (statut actuel : {rdv.StatutLibelle}).");
        }
        rdv.Statut = StatutRdv.Confirme;
        AjouterHistorique("Rendez-vous confirmé : n°" + rdv.Num);
    }

    public void TerminerRendezVous(int numRdv)
    {
        RendezVous rdv = TrouverRendezVous(numRdv);
        if (rdv.Statut != StatutRdv.Confirme)
        {
            throw new InvalidOperationException("Seul un rendez-vous confirmé peut être terminé.");
        }
        rdv.Statut = StatutRdv.Termine;
        AjouterHistorique("Rendez-vous terminé : n°" + rdv.Num);
    }

    public void AnnulerRendezVous(int numRdv)
    {
        RendezVous rdv = TrouverRendezVous(numRdv);
        if (rdv.Statut == StatutRdv.Annule || rdv.Statut == StatutRdv.Termine)
        {
            throw new InvalidOperationException(
                $"Ce rendez-vous ne peut plus être annulé (statut actuel : {rdv.StatutLibelle}).");
        }
        rdv.Statut = StatutRdv.Annule; // le créneau redevient libre
        AjouterHistorique("Rendez-vous annulé : n°" + rdv.Num);
    }

    /// <summary>Supprime définitivement un rendez-vous annulé (List.RemoveAt).</summary>
    public void SupprimerRendezVous(int numRdv)
    {
        for (int i = 0; i < rendezVous.Count; i++)
        {
            if (rendezVous[i].Num == numRdv)
            {
                if (rendezVous[i].Statut != StatutRdv.Annule)
                {
                    throw new InvalidOperationException("Seuls les rendez-vous annulés peuvent être supprimés.");
                }
                rendezVous.RemoveAt(i);
                AjouterHistorique("Rendez-vous supprimé : n°" + numRdv);
                return;
            }
        }
        throw new RendezVousIntrouvableException(numRdv);
    }

    // ------------------------------------------------------------------
    // Filtres avec IEnumerable + yield return (sans LINQ)
    // ------------------------------------------------------------------

    public IEnumerable<RendezVous> ObtenirTousLesRendezVous()
    {
        foreach (RendezVous rdv in rendezVous)
        {
            yield return rdv;
        }
    }

    public IEnumerable<RendezVous> ObtenirRendezVousConfirmes()
    {
        foreach (RendezVous rdv in rendezVous)
        {
            if (rdv.Statut == StatutRdv.Confirme)
            {
                yield return rdv;
            }
        }
    }

    public IEnumerable<RendezVous> ObtenirRendezVousParStatut(StatutRdv statut)
    {
        foreach (RendezVous rdv in rendezVous)
        {
            if (rdv.Statut == statut)
            {
                yield return rdv;
            }
        }
    }

    public IEnumerable<RendezVous> ObtenirRendezVousDuMedecin(int numMedecin)
    {
        foreach (RendezVous rdv in rendezVous)
        {
            if (rdv.Medecin?.Num == numMedecin)
            {
                yield return rdv;
            }
        }
    }

    // ------------------------------------------------------------------
    // Statistiques (out, ref, ForEach)
    // ------------------------------------------------------------------

    /// <summary>Compte les rendez-vous par statut grâce à 4 paramètres out.</summary>
    public void CompterStatuts(out int enAttente, out int confirmes, out int annules, out int termines)
    {
        int nbAttente = 0, nbConfirmes = 0, nbAnnules = 0, nbTermines = 0;

        rendezVous.ForEach(rdv =>
        {
            if (rdv.Statut == StatutRdv.EnAttente) nbAttente++;
            else if (rdv.Statut == StatutRdv.Confirme) nbConfirmes++;
            else if (rdv.Statut == StatutRdv.Annule) nbAnnules++;
            else nbTermines++;
        });

        enAttente = nbAttente;
        confirmes = nbConfirmes;
        annules = nbAnnules;
        termines = nbTermines;
    }

    /// <summary>Recettes prévues = somme des tarifs des rendez-vous confirmés.</summary>
    public double CalculerRecettesPrevues()
    {
        double total = 0;
        foreach (RendezVous rdv in ObtenirRendezVousConfirmes())
        {
            AjouterMontant(ref total, rdv.Medecin.TarifConsultation);
        }
        return total;
    }

    /// <summary>Passage par référence (ref) : la variable de l'appelant est modifiée directement.</summary>
    private static void AjouterMontant(ref double total, double montant)
    {
        total += montant;
    }
}
