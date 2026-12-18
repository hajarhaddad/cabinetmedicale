using CabinetMedicalMetier;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedicalWeb.Controllers;

public class MedecinsController : Controller
{
    public IActionResult Index()
    {
        return View(Cabinet.Instance);
    }

    [HttpPost]
    public IActionResult Ajouter(string nom, string prenom, Specialite specialite, double tarif)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom))
            {
                throw new ArgumentException("Le nom et le prénom sont obligatoires.");
            }
            if (tarif <= 0)
            {
                throw new ArgumentException("Le tarif de consultation doit être supérieur à 0.");
            }

            Medecin medecin = new Medecin(0, nom.Trim(), prenom.Trim(), specialite, tarif);
            Cabinet.Instance.AjouterMedecin(medecin);
            TempData["Succes"] = $"Médecin ajouté : {medecin} (n°{medecin.Num}).";
        }
        catch (Exception e) when (e is ArgumentException || e is InvalidOperationException)
        {
            TempData["Erreur"] = e.Message;
        }
        return RedirectToAction("Index");
    }
}
