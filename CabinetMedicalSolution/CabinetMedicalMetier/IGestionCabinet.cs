namespace CabinetMedicalMetier;

/// <summary>Contrat des opérations de gestion du cabinet.</summary>
public interface IGestionCabinet
{
    void AjouterPatient(Patient patient);
    void AjouterMedecin(Medecin medecin);

    RendezVous PrendreRendezVous(int numPatient, int numMedecin, string date, string creneau,
                                 StatutRdv statut = StatutRdv.EnAttente);
    void ConfirmerRendezVous(int numRdv);
    void TerminerRendezVous(int numRdv);
    void AnnulerRendezVous(int numRdv);
    void SupprimerRendezVous(int numRdv);

    IEnumerable<RendezVous> ObtenirRendezVousConfirmes();
    IEnumerable<RendezVous> ObtenirRendezVousDuMedecin(int numMedecin);

    void AjouterSalleAttente(int numPatient);
    Patient AppelerPatientSuivant();
}
