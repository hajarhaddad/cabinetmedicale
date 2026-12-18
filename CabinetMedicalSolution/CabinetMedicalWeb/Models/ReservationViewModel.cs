namespace CabinetMedicalWeb.Models;

/// <summary>Données du formulaire de prise de rendez-vous.</summary>
public class ReservationViewModel
{
    public int PatientId { get; set; }
    public int MedecinId { get; set; }

    /// <summary>Date au format texte "yyyy-MM-dd".</summary>
    public string Date { get; set; }

    public string Creneau { get; set; }
}
