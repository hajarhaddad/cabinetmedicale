using System.Globalization;
using CabinetMedicalMetier;

// Culture invariante : les nombres des formulaires (ex. 250.5) sont lus de la même façon
// quelle que soit la langue de Windows.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Chargement des données de démonstration dans l'instance partagée du cabinet
Cabinet.Instance.InitialiserDonnees();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
