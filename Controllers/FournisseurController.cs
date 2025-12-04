using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
    public class FournisseurController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}