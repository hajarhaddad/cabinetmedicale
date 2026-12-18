using CabinetMedicalMetier;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedicalWeb.Controllers;

public class SalleAttenteController : Controller
{
    public IActionResult Index()
    {
        return View(Cabinet.Instance);
    }

    /// <summary>Un patient arrive : Enqueue dans la file d'attente.</summary>
    [HttpPost]
    public IActionResult Ajouter(int patientId)
    {
        try
        {
            Cabinet.Instance.AjouterSalleAttente(patientId);
            TempData["Succes"] = "Patient ajouté à la salle d'attente.";
        }
        catch (Exception e) when (e is PatientIntrouvableException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }

    /// <summary>Appelle le premier patient de la file : Dequeue.</summary>
    [HttpPost]
    public IActionResult Appeler()
    {
        Patient patient = Cabinet.Instance.AppelerPatientSuivant();
        if (patient == null)
        {
            TempData["Erreur"] = "La salle d'attente est vide : personne à appeler.";
        }
        else
        {
            TempData["Succes"] = $"{patient.NomComplet} est appelé(e) en consultation.";
        }
        return RedirectToAction("Index");
    }
}
