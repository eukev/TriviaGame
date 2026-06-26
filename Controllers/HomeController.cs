using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Trivia.Models;

namespace Trivia.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Accediendo a las cookies desde HttpContext
            var userIdCookie = HttpContext.Request.Cookies["UserId"];
            var userNameCookie = HttpContext.Request.Cookies["UserName"];

            if (userIdCookie != null && userNameCookie != null)
            {
                // Si las cookies existen, obtén los valores
                int idJugador = int.Parse(userIdCookie); // Convertir el valor de la cookie a entero
                string nombreUsuario = userNameCookie;   // El nombre del usuario ya es un string

                // mostrar el nombre del jugador en la vista o realizar alguna validación.
                ViewBag.NombreUsuario = nombreUsuario;

                // Si necesitas utilizar idJugador para mostrar estadísticas o alguna otra funcionalidad
                ViewBag.IdJugador = idJugador;

                return View();
            }
            else
            {
                // Si no existen las cookies, redirige al login
               
            return RedirectToAction("VLogin", "Login");
            }
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Logout()
        {
            //elimina las cookies
            Response.Cookies.Delete("UserId");
            Response.Cookies.Delete("UserName");
            //redirige a la view de login
            return RedirectToAction("VLogin", "Login");
        }
    }
}
