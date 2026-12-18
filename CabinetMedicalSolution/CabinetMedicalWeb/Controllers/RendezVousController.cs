using CabinetMedicalMetier;
using CabinetMedicalWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedicalWeb.Controllers;

public class RendezVousController : Controller
{
    // ------------------------------------------------------------------
    // Liste + filtres (IEnumerable / yield return côté métier)
    // ------------------------------------------------------------------
    public IActionResult Index(string filtre, int? medecinId)
    {
        filtre ??= "tous";
        Cabinet cabinet = Cabinet.Instance;
        IEnumerable<RendezVous> liste;

        if (filtre == "confirmes")
        {
            liste = cabinet.ObtenirRendezVousConfirmes();
        }
        else if (filtre == "attente")
        {
            liste = cabinet.ObtenirRendezVousParStatut(StatutRdv.EnAttente);
        }
        else if (filtre == "medecin" && medecinId.HasValue)
        {
            liste = cabinet.ObtenirRendezVousDuMedecin(medecinId.Value);
        }
        else
        {
            filtre = "tous";
            liste = cabinet.ObtenirTousLesRendezVous();
        }

        RendezVousListeViewModel modele = new RendezVousListeViewModel
        {
            ListeRendezVous = liste,
            Filtre = filtre,
            MedecinId = medecinId
        };
        return View(modele);
    }

    // ------------------------------------------------------------------
    // Prise de rendez-vous
    // ------------------------------------------------------------------
    [HttpGet]
    public IActionResult Reserver()
    {
        ReservationViewModel formulaire = new ReservationViewModel
        {
            Date = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")
        };
        return View(formulaire);
    }

    [HttpPost]
    public IActionResult Reserver(ReservationViewModel formulaire)
    {
        try
        {
            RendezVous rdv = Cabinet.Instance.PrendreRendezVous(
                formulaire.PatientId, formulaire.MedecinId, formulaire.Date, formulaire.Creneau);

            TempData["Succes"] = $"Rendez-vous n°{rdv.Num} enregistré : {rdv.Date} à {rdv.Creneau} avec {rdv.Medecin}.";
            return RedirectToAction("Index");
        }
        catch (Exception e) when (e is CreneauIndisponibleException
                                  || e is PatientIntrouvableException
                                  || e is ArgumentException)
        {
            // On reste sur le formulaire et on affiche le message d'erreur sur la page
            ViewBag.Erreur = e.Message;
            return View(formulaire);
        }
        finally
        {
            // Exécuté dans tous les cas, réussite ou échec
            Cabinet.Instance.NbTentativesReservation++;
        }
    }

    // ------------------------------------------------------------------
    // Actions sur un rendez-vous
    // ------------------------------------------------------------------
    [HttpPost]
    public IActionResult Confirmer(int id)
    {
        try
        {
            Cabinet.Instance.ConfirmerRendezVous(id);
            TempData["Succes"] = $"Rendez-vous n°{id} confirmé.";
        }
        catch (Exception e) when (e is RendezVousIntrouvableException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Terminer(int id)
    {
        try
        {
            Cabinet.Instance.TerminerRendezVous(id);
            TempData["Succes"] = $"Rendez-vous n°{id} terminé.";
        }
        catch (Exception e) when (e is RendezVousIntrouvableException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Annuler(int id)
    {
        try
        {
            Cabinet.Instance.AnnulerRendezVous(id);
            TempData["Succes"] = $"Rendez-vous n°{id} annulé : le créneau est de nouveau libre.";
        }
        catch (Exception e) when (e is RendezVousIntrouvableException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Supprimer(int id)
    {
        try
        {
            Cabinet.Instance.SupprimerRendezVous(id);
            TempData["Succes"] = $"Rendez-vous n°{id} supprimé.";
        }
        catch (Exception e) when (e is RendezVousIntrouvableException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }
}
