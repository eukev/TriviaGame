using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class JugadorController : Controller
    {
        // GET: JugadorController
        public ActionResult Index()
        {
            return View(new Jugador().GetJugadores());
        }

        // GET: JugadorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: JugadorController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: JugadorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection,Jugador player)
        {
            try
            {
                if (player.Password != player.ConfirmarPassword)
                {
                    TempData["ErrorR"] = "Las contraseñas no coinciden.";
                    return View();
                }

                Jugador existingPlayer = new Jugador().GetJugadorByUsernameOrEmail(player.Usuario, player.Email);

                if (existingPlayer != null)
                {
                    // Si ya existe un usuario con ese nombre o correo, mostrar un mensaje de error
                    TempData["ErrorR"] = "El nombre de usuario o el correo electrónico ya está registrado.";
                    return View();
                }
                // Hacer hash de la contraseña antes de almacenarla
                player.Password = BCrypt.Net.BCrypt.HashPassword(player.Password);

                // Guardar el jugador con la contraseña cifrada
                player.AddJugador(player);// Guardar la cookie con el id del usuario

                return RedirectToAction("VLogin", "Login");
            }
            catch
            {
                return View();
            }
        }

        // GET: JugadorController/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
            return View(new Jugador().GetJugadorById(id));
        }

        // POST: JugadorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection, Jugador j)
        {
            try
            {
                j.EditJugador(j);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: JugadorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(new Jugador().GetJugadorById(id));
        }

        // POST: JugadorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection,Jugador player)
        {
            try
            {
                player.DeleteJugador(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
