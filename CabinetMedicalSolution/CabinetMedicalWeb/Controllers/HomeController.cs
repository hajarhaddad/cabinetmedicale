using CabinetMedicalMetier;
using Microsoft.AspNetCore.Mvc;

namespace CabinetMedicalWeb.Controllers;

public class HomeController : Controller
{
    /// <summary>Tableau de bord : compteurs, salle d'attente, historique.</summary>
    public IActionResult Index()
    {
        return View(Cabinet.Instance);
    }

    /// <summary>Retire la dernière action de l'historique (Stack.Pop).</summary>
    [HttpPost]
    public IActionResult RetirerAction()
    {
        string retiree = Cabinet.Instance.RetirerDerniereAction();
        if (retiree == null)
        {
            TempData["Erreur"] = "L'historique est déjà vide.";
        }
        else
        {
            TempData["Succes"] = "Action retirée de l'historique : " + retiree;
        }
        return RedirectToAction("Index");
    }
}
