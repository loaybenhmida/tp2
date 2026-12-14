using Microsoft.EntityFrameworkCore;
using LocationVoitures.Web.Models;

namespace LocationVoitures.Web.Data
{
    /// <summary>
    /// Contexte de données principal de l'application.
    /// Il hérite de DbContext et gère la session avec SQL Server.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Table 1 : Segments & Catégories de véhicules
        public DbSet<CategoryVoiture> CategoriesVoitures { get; set; }

        // Table 2 : Flotte de véhicules en location
        public DbSet<Voiture> Voitures { get; set; }
    }
}
