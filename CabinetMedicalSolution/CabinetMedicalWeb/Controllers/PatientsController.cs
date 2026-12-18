using CabinetMedicalMetier;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedicalWeb.Controllers;

public class PatientsController : Controller
{
    public IActionResult Index()
    {
        return View(Cabinet.Instance);
    }

    [HttpPost]
    public IActionResult Ajouter(string nom, string prenom, string telephone, int? age, bool? assure)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
            {
                throw new ArgumentException("Le nom et le prénom sont obligatoires.");
            }

            // Numéro 0 : le cabinet attribue automatiquement le prochain numéro libre
            Patient patient = new Patient(0, nom.Trim(), prenom.Trim(), telephone, age, assure);
            Cabinet.Instance.AjouterPatient(patient);
            TempData["Succes"] = $"Patient ajouté : {patient.NomComplet} (n°{patient.Num}).";
        }
        catch (Exception e) when (e is ArgumentException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }
}
