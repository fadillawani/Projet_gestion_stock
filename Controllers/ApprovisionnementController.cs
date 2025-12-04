using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Models; 
using Data;  

namespace Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly AppDbContext _context;

        public ApprovisionnementController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------------
        // LISTE AVEC FILTRE PAR DATE
        // --------------------------
        [HttpGet]
        public IActionResult Index(string search, DateTime? dateDebut, DateTime? dateFin, int page = 1)
{
    int pageSize = 5; // nombre d'éléments par page

    var query = _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Article)
                .AsQueryable();

    // Filtre par recherche (si besoin)
    if (!string.IsNullOrEmpty(search))
    {
        query = query.Where(a => a.Reference.Contains(search)
                              || a.Article.libelle.Contains(search)
                              || a.Fournisseur.Nom.Contains(search));
    }

    // Filtre par date
    if (dateDebut.HasValue)
    {
        var d1 = DateTime.SpecifyKind(dateDebut.Value, DateTimeKind.Utc);
        query = query.Where(a => a.DateApprovisionnement >= d1);
    }

    if (dateFin.HasValue)
    {
        var d2 = DateTime.SpecifyKind(dateFin.Value, DateTimeKind.Utc);
        query = query.Where(a => a.DateApprovisionnement <= d2);
    }

    query = query.OrderByDescending(a => a.DateApprovisionnement);

    // Total d'éléments pour pagination
    int totalItems = query.Count();

    // Récupérer seulement les éléments de la page
    var liste = query.Skip((page - 1) * pageSize)
                     .Take(pageSize)
                     .ToList();

    // Passer infos pagination à la vue
    ViewBag.CurrentPage = page;
    ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

    return View(liste);
}
        // --------------------------
        // FORMULAIRE D’AJOUT
        // --------------------------
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // --------------------------
        // SAUVEGARDE EN BD
        // --------------------------
        [HttpPost]
        public IActionResult Create(Approvisionnement model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Approvisionnements.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
