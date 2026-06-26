using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class RespuestasController : Controller
    {
        // GET: RespuestasController
        public ActionResult Index()
        {
            return View(new OpRespuesta().GetRespuestas());
        }

        // GET: RespuestasController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: RespuestasController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: RespuestasController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection,OpRespuesta opres)
        {
            try
            {
                opres.AddRespuesta(opres);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(opres);
            }
        }

        // GET: RespuestasController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(new OpRespuesta().ResById(id));
        }

        // POST: RespuestasController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection,OpRespuesta opres)
        {
            try
            {
                opres.EditRespuestas(opres);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: RespuestasController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(new OpRespuesta().ResById(id));
        }

        // POST: RespuestasController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,OpRespuesta opres)
        {
            try
            {
                opres.DeleteRespuesta(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }//end delete


    }
}
