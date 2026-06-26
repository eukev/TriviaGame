using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class EstadisticaController : Controller
    {
        // GET: EstadisticaController
        public ActionResult Index()
        {
            var jugadorT = new Jugador().GetJugadores();//obtinene todos las jugadores

            ViewData["namejuagdor"] = jugadorT.ToDictionary(j=>j.IdJugador,j=>j.Usuario);//con el operador lamda se obtinen el name de acuerdo a su id

            return View(new Estadistica().GetEstadisticas());
        }
        public ActionResult IndexGame()
        {
            var jugadorT = new Jugador().GetJugadores();//obtinene todas los jugadores
            var jugadorP = new Estadistica().GetEstadisticas();

            //se obtienen las cookies
            var userIdCookie = HttpContext.Request.Cookies["UserId"];
            var userNameCookie = HttpContext.Request.Cookies["UserName"];

            int id = int.Parse(userIdCookie);
            string nombreUsuario = userNameCookie;

            //se valida si ya tiene una estadistica en la bd
            Estadistica estadistica = new Estadistica().byPlayer(id);
            var pts= 0;

            //valida que el objeto regrese con datos
            if (estadistica==null)
            {
                pts = 0;
            }
            else
            {
                //se le asigna el puntaje que ya tiene
                pts = estadistica.Puntaje;
               
            }
          
            //se manda la data a la view
             ViewBag.NombreUsuario = nombreUsuario;
                ViewBag.Puntos = pts;
            /*
             
            var jugadorT = new Jugador().GetJugadores();//obtinene todas los jugadores
            var jugadorP = new Estadistica().GetEstadisticas();
            var userIdCookie = HttpContext.Request.Cookies["UserId"];
            int id = int.Parse(userIdCookie);

            var tpunto = new Estadistica().byPlayer(id);
            var pts = tpunto.Puntaje;
            var userNameCookie = HttpContext.Request.Cookies["UserName"];
            

                string nombreUsuario = userNameCookie;
            ViewBag.NombreUsuario = nombreUsuario;
            ViewBag.Puntos = pts.
           


            ViewData["namejuagdor"] = jugadorT.ToDictionary(j => j.IdJugador, j => j.Usuario);

            return View(new Estadistica().GetEstadisticas());
             */
            ViewData["namejuagdor"] = jugadorT.ToDictionary(j => j.IdJugador, j => j.Usuario);

            return View(new Estadistica().GetEstadisticas());
        }
        // GET: EstadisticaController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: EstadisticaController/Create
        public ActionResult Create()
        {
            var player = new Jugador().GetJugadores();
            var selectlst = player.Select(p=>new SelectListItem { Value = p.IdJugador.ToString(), Text = $"{p.Usuario}" }).ToList();
            ViewData["jugadorxestadistica"] = new SelectList(selectlst,"Value","Text");

            return View();
        }

        // POST: EstadisticaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection,Estadistica est)
        {
            try
            {
                var player = new Jugador().GetJugadores();
                ViewData["jugadorxestadistica"] = new SelectList(player, "Value", "Text");

                est.AddEstadistica(est);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                var player = new Jugador().GetJugadores();
                ViewData["jugadorxestadistica"] = new SelectList(player, "Value", "Text");

                return View(est);

            }
        }

        // GET: EstadisticaController/Edit/5
        public ActionResult Edit(int id)
        {
            var player = new Jugador().GetJugadores();
            var selectlst = player.Select(p => new SelectListItem { Value = p.IdJugador.ToString(), Text = $"{p.Usuario}" }).ToList();
            ViewData["jugadorxestadistica"] = new SelectList(selectlst, "Value", "Text");

            return View(new Estadistica().EstaById(id));
        }

        // POST: EstadisticaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection,Estadistica ws)
        {
            try
            {
                ws.EditEstadistica(ws);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: EstadisticaController/Delete/5
        public ActionResult Delete(int id)
        {
            var jugadorT = new Jugador().GetJugadores();//obtinene todas las categorias
            ViewData["namejuagdor"] = jugadorT.ToDictionary(j => j.IdJugador, j => j.Usuario);

            return View(new Estadistica().EstaById(id));
        }

        // POST: EstadisticaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,Estadistica es)
        {
            try
            {
                es.DeleteEsta(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
