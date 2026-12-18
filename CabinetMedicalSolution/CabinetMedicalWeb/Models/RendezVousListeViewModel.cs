using CabinetMedicalMetier;

namespace CabinetMedicalWeb.Models;

/// <summary>Liste filtrée des rendez-vous + filtre actif.</summary>
public class RendezVousListeViewModel
{
    public IEnumerable<RendezVous> ListeRendezVous { get; set; }
    public string Filtre { get; set; }
    public int? MedecinId { get; set; }
}
