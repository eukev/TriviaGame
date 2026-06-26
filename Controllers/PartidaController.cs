using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Trivia.Models;
namespace Trivia.Controllers
{
    public class PartidaController : Controller
    {
        // GET: PartidaController
        public ActionResult Index()
        {
            var JugadorT = new Jugador().GetJugadores();//obtinene todas las categorias
            //con ayuda de un diccionario se manda la info requerida a la view

            //con el id se obtiene los jugadores
            ViewData["Jugadores"] = JugadorT.ToDictionary(j =>j.IdJugador, c => c.Usuario);

            return View(new Partida().GetPartidas());
        }

        // GET: PartidaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PartidaController/Create
        public ActionResult Create()
        {
            var Jugadores = new Jugador().GetJugadores();
            var selectlist = Jugadores.Select(c => new SelectListItem { Value = c.IdJugador.ToString(), Text = $"{c.Usuario}" }).ToList();

            ViewData["jugadorxpartida"] = new SelectList(selectlist, "Value", "Text");

            return View();
        }

        // POST: PartidaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection, Partida p)
        {
            try
            {
                var Jugadores = new Jugador().GetJugadores();
                ViewData["jugadorxpartida"] = new SelectList(Jugadores, "Value", "Text");

                p.AddPartida(p);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var Jugadores = new Jugador().GetJugadores();
                ViewData["jugadorxpartida"] = new SelectList(Jugadores, "Value", "Text");

                return View(p);
            }
        }


        public ActionResult Crear( Partida p)
        {
            try
            {
              
                p.AddPartida(p);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var Jugadores = new Jugador().GetJugadores();
                ViewData["jugadorxpartida"] = new SelectList(Jugadores, "Value", "Text");

                return View(p);
            }
        }
        // GET: PartidaController/Edit/5
        public ActionResult Edit(int id)
        {
            var Jugadores = new Jugador().GetJugadores();
            var selectlist = Jugadores.Select(c => new SelectListItem { Value = c.IdJugador.ToString(), Text = $"{c.Usuario}" }).ToList();

            ViewData["jugadorxpartida"] = new SelectList(selectlist, "Value", "Text");

            return View(new Partida().GetPartidaByid(id));
        }

        // POST: PartidaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection,Partida p)
        {
            try
            {
                p.EditPartida(p); 
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PartidaController/Delete/5
        public ActionResult Delete(int id)
        {
            var JugadorT = new Jugador().GetJugadores();//obtinene todas las categorias
            ViewData["Jugadores"] = JugadorT.ToDictionary(j => j.IdJugador, c => c.Usuario);

            return View(new Partida().GetPartidaByid(id));
        }

        // POST: PartidaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,Partida p)
        {
            try
            {
                p.DeletePartida(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
