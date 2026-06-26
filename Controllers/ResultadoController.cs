using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class ResultadoController : Controller
    {
        // GET: ResultadoController
        public ActionResult Index()
        {
            var PreguntasT = new Pregunta().GetPreguntas();//obtinene todas las categorias
            ViewData["Preguntas"] = PreguntasT.ToDictionary(c => c.IdPregunta, c => c._Pregunta);

            var RespuestasT = new OpRespuesta().GetRespuestas();//obtinene todas las categorias
           ViewData["Respuestas"] = RespuestasT.ToDictionary(c => c.IdRespuesta , c => c.Respuesta);

            
            return View(new Resultado().GetResultados());
        }

        // GET: ResultadoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ResultadoController/Create
        public ActionResult Create()
        {
            var pregunta = new Pregunta().GetPreguntas();
            var selectlist = pregunta.Select(c => new SelectListItem { Value = c.IdPregunta.ToString(), Text = $"{c._Pregunta}" }).ToList();

            ViewData["preguntaxresultado"] = new SelectList(selectlist, "Value", "Text");

            var respuesta = new OpRespuesta().GetRespuestas();
            var selectlist2 = respuesta.Select(c => new SelectListItem { Value = c.IdRespuesta.ToString(), Text = $"{c.Respuesta}" }).ToList();

            ViewData["respuestaxresultado"] = new SelectList(selectlist2, "Value", "Text");

            
            
            return View();
        }

        // POST: ResultadoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection,Resultado res)
        {
            try
            {
                var pregunta = new Pregunta().GetPreguntas();
                ViewData["preguntaxresultado"] = new SelectList(pregunta, "Value", "Text");

                var respuesta = new OpRespuesta().GetRespuestas();
                ViewData["respuestaxresultado"] = new SelectList(respuesta, "Value", "Text");


                res.AddResultado(res);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var pregunta = new Pregunta().GetPreguntas();
                ViewData["preguntaxresultado"] = new SelectList(pregunta, "Value", "Text");

                var respuesta = new OpRespuesta().GetRespuestas();
                ViewData["respuestaxresultado"] = new SelectList(respuesta, "Value", "Text");

                return View(res);
            }
        }

        // GET: ResultadoController/Edit/5
        public ActionResult Edit(int id)
        {
            var pregunta = new Pregunta().GetPreguntas();
            var selectlist = pregunta.Select(c => new SelectListItem { Value = c.IdPregunta.ToString(), Text = $"{c._Pregunta}" }).ToList();

            ViewData["preguntaxresultado"] = new SelectList(selectlist, "Value", "Text");

            var respuesta = new OpRespuesta().GetRespuestas();
            var selectlist2 = respuesta.Select(c => new SelectListItem { Value = c.IdRespuesta.ToString(), Text = $"{c.Respuesta}" }).ToList();

            ViewData["respuestaxresultado"] = new SelectList(selectlist2, "Value", "Text");

            return View(new Resultado().GetResultadoById(id));
        }

        // POST: ResultadoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection,Resultado res)
        {
            try
            {
                res.EditResultado(res);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ResultadoController/Delete/5
        public ActionResult Delete(int id)
        {
            var PreguntasT = new Pregunta().GetPreguntas();//obtinene todas las categorias
            ViewData["Preguntas"] = PreguntasT.ToDictionary(c => c.IdPregunta, c => c._Pregunta);

            var RespuestasT = new OpRespuesta().GetRespuestas();//obtinene todas las categorias
            ViewData["Respuestas"] = RespuestasT.ToDictionary(c => c.IdRespuesta, c => c.Respuesta);

            return View(new Resultado().GetResultadoById(id));
        }

        // POST: ResultadoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,Resultado res)
        {
            try
            {
                res.DeleteResultado(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
