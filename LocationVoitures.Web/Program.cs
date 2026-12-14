using Microsoft.EntityFrameworkCore;
using LocationVoitures.Web.Data;
using LocationVoitures.Web.Repositories;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. CONFIGURATION DU DBCONTEXT AVEC SQL SERVER LOCALDB
// =========================================================================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// =========================================================================
// 2. ENREGISTREMENT DU REPOSITORY DES CATÉGORIES (Cycle Scoped)
// =========================================================================
builder.Services.AddScoped<ICategoryVoitureRepository, CategoryVoitureRepository>();

// =========================================================================
// 3. ENREGISTREMENT DU REPOSITORY DES VOITURES (Cycle Scoped)
// =========================================================================
builder.Services.AddScoped<IVoitureRepository, VoitureRepository>();

// Ajout du support pour Contrôleurs et Vues MVC
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Initialisation des données par défaut (3 catégories + 4 véhicules) si la base est vide
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Seed(dbContext);
}

// Configuration du pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Indispensable pour servir les images depuis wwwroot

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
