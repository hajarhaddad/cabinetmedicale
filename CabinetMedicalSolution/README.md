# CabinetMedicalSolution

Mini-projet .NET / C# (4IIR) : application web de gestion de réservation d'un cabinet médical.
Les données sont stockées **en mémoire** (instance partagée `Cabinet.Instance`) : elles sont
réinitialisées à chaque redémarrage de l'application.

## Lancer le projet

**Visual Studio 2022 (17.8 ou plus, charge de travail « ASP.NET et développement web », SDK .NET 8)**

1. Ouvrir `CabinetMedicalSolution.sln`.
2. Clic droit sur `CabinetMedicalWeb` > *Définir comme projet de démarrage*.
3. Appuyer sur **F5** (ou Ctrl+F5). Le navigateur s'ouvre sur `http://localhost:5080`.

**Ligne de commande**

```
dotnet run --project CabinetMedicalWeb
```

Puis ouvrir l'adresse affichée dans le terminal (par défaut `http://localhost:5080`).

## Structure

```
CabinetMedicalSolution.sln
├── CabinetMedicalMetier   (bibliothèque de classes .NET 8, logique métier)
│   ├── Personne.cs, Patient.cs, Medecin.cs, Secretaire.cs
│   ├── RendezVous.cs, Enums.cs
│   ├── CreneauIndisponibleException.cs, RendezVousIntrouvableException.cs, PatientIntrouvableException.cs
│   ├── IGestionCabinet.cs
│   ├── CabinetPatients.cs     (classe partielle - partie 1 : patients, médecins, Queue, Stack)
│   └── CabinetRendezVous.cs   (classe partielle - partie 2 : rendez-vous, yield return, stats)
└── CabinetMedicalWeb      (ASP.NET Core MVC, référence CabinetMedicalMetier)
    ├── Controllers : Home, Patients, Medecins, RendezVous, SalleAttente
    ├── Views, Models, wwwroot/css/site.css
    └── Program.cs
```

## Où trouver chaque notion du cours

| Notion | Fichier |
|---|---|
| Classe abstraite, constructeurs, `ToString`, méthode abstraite | `Personne.cs` |
| Héritage `: base(...)`, classe `sealed` | `Patient.cs`, `Medecin.cs`, `Secretaire.cs` |
| `Equals` avec `is` | `Personne.cs` |
| Attribut `static` incrémenté dans le constructeur | `RendezVous.NbrRendezVous` |
| `Deconstruct(out ...)` | `RendezVous.cs`, utilisé dans `Cabinet.DecrireRendezVous` |
| `?.`, `is`, `as`, pattern matching (`is Medecin m`) | `Cabinet.DecrirePersonne` (`CabinetPatients.cs`) |
| Classe partielle sur 2 fichiers + interface | `CabinetPatients.cs`, `CabinetRendezVous.cs`, `IGestionCabinet.cs` |
| `yield return` | `ObtenirRendezVousConfirmes`, `ObtenirRendezVousDuMedecin`, `ObtenirRendezVousParStatut`, `ObtenirHistorique` |
| Nullable `int?` / `bool?`, `.HasValue`, `??`, `??=` | `Patient.cs`, `RendezVousController.Index` |
| `enum` + expression `switch` | `Enums.cs`, `RendezVous.LibelleStatut`, `Medecin.ObtenirLibelleSpecialite` |
| Tableau `string[]` des créneaux | `Cabinet.Creneaux` |
| `out`, `ref`, `params`, arguments nommés, valeurs par défaut | `TryObtenirPatient`, `CompterStatuts`, `AjouterMontant`, `AjouterHistorique`, `InitialiserDonnees` |
| Visibilité `public` / `private` / `protected` / `internal` | `Personne.FormaterIdentite` (protected), `Cabinet.AjouterHistorique` (internal) |
| Exceptions personnalisées + `catch ... when (...)` + `finally` | `*Exception.cs`, `RendezVousController.cs` |
| `List`, `Dictionary`, `Queue`, `Stack` | `CabinetPatients.cs` / `CabinetRendezVous.cs` |

## Répartition conseillée en binôme

- Étudiant A : `CabinetPatients.cs`, contrôleurs Patients / Medecins / SalleAttente.
- Étudiant B : `CabinetRendezVous.cs`, contrôleur RendezVous.

## Remarque

L'accès à la collection partagée n'est pas protégé contre les accès simultanés : c'est suffisant
pour une démonstration à un seul utilisateur.
