using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class CategoriaControlller : Controller
    {
        // GET: CategoriaControlller
        public ActionResult Index()
        {
            return View(new Categoria().GetCategorias());
        }

        // GET: CategoriaControlller/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CategoriaControlller/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoriaControlller/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection, Categoria ca)
        {
            try
            {
                ca.AddCategoria(ca);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoriaControlller/Edit/5
        public ActionResult Edit(int id)
        {
            return View(new Categoria().GetCategoriaById(id));
        }

        // POST: CategoriaControlller/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection, Categoria c)
        {
            try
            {
                c.EditCategoria(c);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CategoriaControlller/Delete/5
        public ActionResult Delete(int id)
        {
            return View(new Categoria().GetCategoriaById(id));
        }

        // POST: CategoriaControlller/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection, Categoria c)
        {
            try
            {
                c.DeleteCategoria(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
