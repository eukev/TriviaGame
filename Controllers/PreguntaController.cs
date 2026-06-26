using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class PreguntaController : Controller
    {
        // GET: PreguntaController
        public ActionResult Index()
        {
            var preguntas = new Pregunta().GetPreguntas(); // Obtienes todas las preguntas
            var categoriasT = new Categoria().GetCategorias();//obtinene todas las categorias

            ViewData["Categorias"] = categoriasT.ToDictionary(c => c.IdCategoria, c => c.NombreCategoria);

            return View(preguntas);
            //  var questtion_ = Pregunta.Include().ToListAsync();
            //return View(new Pregunta().GetPreguntas());
        }

        // GET: PreguntaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PreguntaController/Create
        public ActionResult Create()
        {

            var categora = new Categoria().GetCategorias();
            var selectlist = categora.Select(c => new SelectListItem { Value = c.IdCategoria.ToString(),Text = $"{c.NombreCategoria}" }).ToList();

            ViewData["preguntaxcategoria"] = new SelectList(selectlist, "Value", "Text");
            return View();
        }

        // POST: PreguntaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection, Pregunta p)
        {
            try
            {

                var categoras = new Categoria().GetCategorias();
                ViewData["preguntaxcategoria"] = new SelectList(categoras, "id_categoria", "nom_categoria");
                
                p.AddPregunta(p);
                return RedirectToAction(nameof(Index));



            }
            catch
            {
                var categora = new Categoria().GetCategorias();
                ViewData["preguntaxcategoria"]=new SelectList(categora,"id_categoria","nom_categoria");
                return View(p);
            }
        }

        // GET: PreguntaController/Edit/5
        public ActionResult Edit(int id)
        {

            var categora = new Categoria().GetCategorias();
            var selectlist = categora.Select(c => new SelectListItem { Value = c.IdCategoria.ToString(), Text = $"{c.NombreCategoria}" }).ToList();

            ViewData["preguntaxcategoria"] = new SelectList(selectlist, "Value", "Text");

            return View(new Pregunta().PreguntaById(id));
        }

        // POST: PreguntaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection,Pregunta quest)
        {
            try
            {
                quest.EditPregunta(quest);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PreguntaController/Delete/5
        public ActionResult Delete(int id)
        {
            var AllCategorias = new Categoria().GetCategorias();//obtinene todas las 
            ViewData["nombreCategoria"] = AllCategorias.ToDictionary(d => d.IdCategoria, d => d.NombreCategoria);
            return View(new Pregunta().PreguntaById(id));
        }

        // POST: PreguntaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,Pregunta QUest)
        {
            try
            {
                QUest.DeletePregunta(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
