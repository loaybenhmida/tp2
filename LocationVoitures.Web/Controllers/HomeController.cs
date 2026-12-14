using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LocationVoitures.Web.Models;
using LocationVoitures.Web.Repositories;

namespace LocationVoitures.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVoitureRepository _voitureRepository;

        // Injection du repository par constructeur (aucun accès direct au DbContext ici)
        public HomeController(IVoitureRepository voitureRepository)
        {
            _voitureRepository = voitureRepository;
        }

        public IActionResult Index()
        {
            // GetAll() charge aussi la catégorie de chaque voiture (Include / Eager Loading)
            var voitures = _voitureRepository.GetAll();
            return View(voitures);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
