namespace CabinetMedicalMetier;

/// <summary>
/// PARTIE 1 de la classe partielle Cabinet (binôme étudiant A) :
/// patients, médecins, salle d'attente (Queue), historique (Stack) et données initiales.
/// </summary>
public partial class Cabinet : IGestionCabinet
{
    // ------------------------------------------------------------------
    // Instance unique partagée par toute l'application web (stockage en mémoire)
    // ------------------------------------------------------------------
    public static Cabinet Instance { get; } = new Cabinet();

    // ------------------------------------------------------------------
    // Collections (Chapitre 7)
    // ------------------------------------------------------------------
    private Dictionary<int, Patient> patients = new Dictionary<int, Patient>();
    private List<Medecin> medecins = new List<Medecin>();
    private Queue<Patient> salleAttente = new Queue<Patient>();   // FIFO
    private Stack<string> historique = new Stack<string>();      // LIFO

    private int prochainNumPatient = 1;
    private int prochainNumMedecin = 1;

    // Accès en lecture aux collections pour la couche web
    public Dictionary<int, Patient> Patients => patients;
    public List<Medecin> Medecins => medecins;
    public Queue<Patient> SalleAttente => salleAttente;

    public Secretaire Secretaire { get; set; }
    public Patient DernierPatientAppele { get; set; }

    /// <summary>Nombre de tentatives de réservation (réussies ou non).</summary>
    public int NbTentativesReservation { get; set; }

    /// <summary>Constructeur privé : on passe par Cabinet.Instance.</summary>
    private Cabinet()
    {
    }

    // ------------------------------------------------------------------
    // Patients (Dictionary<int, Patient>)
    // ------------------------------------------------------------------

    /// <summary>Ajoute un patient. Si son numéro est 0, un numéro est attribué automatiquement.</summary>
    public void AjouterPatient(Patient patient)
    {
        if (patient.Num == 0)
        {
            patient.Num = prochainNumPatient;
        }
        if (patients.ContainsKey(patient.Num))
        {
            throw new ArgumentException($"Un patient porte déjà le numéro {patient.Num}.");
        }
        patients.Add(patient.Num, patient);
        if (patient.Num >= prochainNumPatient)
        {
            prochainNumPatient = patient.Num + 1;
        }
        AjouterHistorique("Patient ajouté :", patient.NomComplet);
    }

    /// <summary>Retourne un patient par son numéro, sinon lève PatientIntrouvableException.</summary>
    public Patient ObtenirPatient(int num)
    {
        if (!patients.ContainsKey(num))
        {
            throw new PatientIntrouvableException(num);
        }
        return patients[num];
    }

    /// <summary>Version avec paramètre out : retourne false au lieu de lever une exception.</summary>
    public bool TryObtenirPatient(int num, out Patient patient)
    {
        if (patients.ContainsKey(num))
        {
            patient = patients[num];
            return true;
        }
        patient = null;
        return false;
    }

    // ------------------------------------------------------------------
    // Médecins (List<Medecin>)
    // ------------------------------------------------------------------

    public void AjouterMedecin(Medecin medecin)
    {
        if (medecin.Num == 0)
        {
            medecin.Num = prochainNumMedecin;
        }
        if (MedecinExiste(medecin.Num))
        {
            throw new ArgumentException($"Un médecin porte déjà le numéro {medecin.Num}.");
        }
        medecins.Add(medecin);
        if (medecin.Num >= prochainNumMedecin)
        {
            prochainNumMedecin = medecin.Num + 1;
        }
        AjouterHistorique("Médecin ajouté :", medecin.ToString());
    }

    /// <summary>Recherche d'un médecin avec Find (retourne null s'il n'existe pas).</summary>
    public Medecin TrouverMedecin(int num)
    {
        return medecins.Find(m => m.Num == num);
    }

    public bool MedecinExiste(int num)
    {
        return medecins.Exists(m => m.Num == num);
    }

    // ------------------------------------------------------------------
    // Équipe : polymorphisme, is / as / pattern matching / ?.
    // ------------------------------------------------------------------

    /// <summary>Retourne la secrétaire et les médecins sous forme de liste de Personne.</summary>
    public List<Personne> ObtenirEquipe()
    {
        List<Personne> equipe = new List<Personne>();
        if (Secretaire != null)
        {
            equipe.Add(Secretaire);
        }
        medecins.ForEach(m => equipe.Add(m));
        return equipe;
    }

    /// <summary>Décrit le rôle d'une personne selon son type réel.</summary>
    public string DecrirePersonne(Personne personne)
    {
        if (personne is Medecin medecin)               // pattern matching
        {
            return $"Médecin - {medecin.SpecialiteLibelle}";
        }

        Secretaire secretaire = personne as Secretaire; // conversion avec "as"
        if (secretaire != null)
        {
            return $"Secrétaire - {secretaire.Poste}";
        }

        if (personne is Patient patient)
        {
            return $"Patient - {patient.Telephone}";
        }

        return personne?.ToString() ?? "Personne inconnue";
    }

    // ------------------------------------------------------------------
    // Salle d'attente (Queue : premier arrivé, premier appelé)
    // ------------------------------------------------------------------

    public void AjouterSalleAttente(int numPatient)
    {
        if (!TryObtenirPatient(numPatient, out Patient patient))
        {
            throw new PatientIntrouvableException(numPatient);
        }
        if (salleAttente.Contains(patient))
        {
            throw new InvalidOperationException($"{patient.NomComplet} est déjà en salle d'attente.");
        }
        salleAttente.Enqueue(patient);
        AjouterHistorique("Arrivée en salle d'attente :", patient.NomComplet);
    }

    /// <summary>Appelle le patient suivant (Dequeue). Retourne null si la salle est vide.</summary>
    public Patient AppelerPatientSuivant()
    {
        if (salleAttente.Count == 0)
        {
            return null;
        }
        Patient suivant = salleAttente.Dequeue();
        DernierPatientAppele = suivant;
        AjouterHistorique("Patient appelé :", suivant.NomComplet);
        return suivant;
    }

    /// <summary>Regarde qui sera appelé ensuite, sans le retirer (Peek).</summary>
    public Patient VoirProchainPatient()
    {
        if (salleAttente.Count == 0)
        {
            return null;
        }
        return salleAttente.Peek();
    }

    // ------------------------------------------------------------------
    // Historique des actions (Stack : la plus récente en premier)
    // ------------------------------------------------------------------

    /// <summary>
    /// Méthode internal : utilisable seulement dans cet assembly.
    /// "params" permet de passer autant de morceaux de texte qu'on veut.
    /// </summary>
    internal void AjouterHistorique(string type, params string[] details)
    {
        historique.Push($"{type} {string.Join(" ", details)}");
    }

    /// <summary>Dernière action enregistrée (Peek), ou null si l'historique est vide.</summary>
    public string DerniereAction()
    {
        if (historique.Count == 0)
        {
            return null;
        }
        return historique.Peek();
    }

    /// <summary>Retire et retourne la dernière action (Pop), ou null si l'historique est vide.</summary>
    public string RetirerDerniereAction()
    {
        if (historique.Count == 0)
        {
            return null;
        }
        return historique.Pop();
    }

    /// <summary>Retourne les N dernières actions (valeur par défaut : 5) avec yield return.</summary>
    public IEnumerable<string> ObtenirHistorique(int nombre = 5)
    {
        int compteur = 0;
        foreach (string action in historique)
        {
            if (compteur >= nombre)
            {
                yield break;
            }
            yield return action;
            compteur++;
        }
    }

    // ------------------------------------------------------------------
    // Données initiales : 1 secrétaire, 3 médecins, 3 patients, 2 rendez-vous
    // ------------------------------------------------------------------

    public void InitialiserDonnees()
    {
        if (patients.Count > 0 || medecins.Count > 0)
        {
            return; // déjà initialisé
        }

        Secretaire = new Secretaire(1, "Idrissi", "Salma", poste: "Accueil et agenda");

        AjouterMedecin(new Medecin(0, "Benali", "Karim", Specialite.Generaliste, 250));
        AjouterMedecin(new Medecin(0, "El Fassi", "Nadia", Specialite.Dentiste, 400));
        AjouterMedecin(new Medecin(0, "Tazi", "Youssef", Specialite.Cardiologue, tarifConsultation: 500));

        AjouterPatient(new Patient(0, "Berrada", "Amina", "0661-112233", 34, true));
        AjouterPatient(new Patient(0, "Chraibi", "Omar", "0662-445566", 52, false));
        AjouterPatient(new Patient(0, "Mansouri", "Leila", age: 8));

        string demain = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
        string apresDemain = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd");

        // Arguments nommés + valeur par défaut du paramètre "statut"
        PrendreRendezVous(numPatient: 1, numMedecin: 1, date: demain, creneau: "09:00",
                          statut: StatutRdv.Confirme);
        PrendreRendezVous(numPatient: 3, numMedecin: 2, date: apresDemain, creneau: "14:00");

        historique.Clear();
        AjouterHistorique("Données de démonstration chargées.");
    }
}
