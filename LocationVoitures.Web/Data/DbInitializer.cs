using LocationVoitures.Web.Models;

namespace LocationVoitures.Web.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (context.CategoriesVoitures.Any())
            {
                return;
            }

            var categories = new List<CategoryVoiture>
            {
                new CategoryVoiture
                {
                    Libelle = "Citadine",
                    Description = "Des voitures compactes et économiques, idéales pour les déplacements en ville."
                },
                new CategoryVoiture
                {
                    Libelle = "Berline",
                    Description = "Des voitures confortables adaptées aux longs trajets et voyages d'affaires."
                },
                new CategoryVoiture
                {
                    Libelle = "Commerciale",
                    Description = "Des véhicules adaptés au transport professionnel de marchandises."
                }
            };

            context.CategoriesVoitures.AddRange(categories);
            context.SaveChanges();

            foreach (var category in categories)
            {
                category.ImageUrl = $"/uploads/categories/category_{category.Id}.jpg";
            }
            context.SaveChanges();

            if (!context.Voitures.Any())
            {
                var voitures = new List<Voiture>
                {
                    new Voiture
                    {
                        Marque = "Renault",
                        Modele = "Clio 5",
                        Matricule = "235 TUN 1010",
                        Annee = 2024,
                        PrixJour = 85.00m,
                        EstDisponible = true,
                        CategoryVoitureId = categories[0].Id
                    },
                    new Voiture
                    {
                        Marque = "Peugeot",
                        Modele = "208",
                        Matricule = "238 TUN 3045",
                        Annee = 2024,
                        PrixJour = 90.00m,
                        EstDisponible = true,
                        CategoryVoitureId = categories[0].Id
                    },
                    new Voiture
                    {
                        Marque = "Peugeot",
                        Modele = "508 GT",
                        Matricule = "220 TUN 2020",
                        Annee = 2023,
                        PrixJour = 160.00m,
                        EstDisponible = false,
                        CategoryVoitureId = categories[1].Id
                    },
                    new Voiture
                    {
                        Marque = "Renault",
                        Modele = "Kangoo Express",
                        Matricule = "241 TUN 7788",
                        Annee = 2025,
                        PrixJour = 130.00m,
                        EstDisponible = true,
                        CategoryVoitureId = categories[2].Id
                    }
                };

                context.Voitures.AddRange(voitures);
                context.SaveChanges();
            }
        }
    }
}
