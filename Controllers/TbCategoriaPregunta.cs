using Microsoft.AspNetCore.Mvc;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class TbCategoriaPregunta : Controller
    {
        //resyl norma
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {

            return View();
        }
    }
}
