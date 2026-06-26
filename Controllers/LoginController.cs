using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Scripting;
using Trivia.Models;
namespace Trivia.Controllers
{
    public class LoginController : Controller
    {
        //muetra el formulario de la vista VLogin de Login
        public IActionResult VLogin()
        {
            var userId = Request.Cookies["UserId"];
            var userName = Request.Cookies["UserName"];
            if (!string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Index", "Home"); // Redirigir si ya está logueado
            }

            return View(); // Mostrar la vista de login si no está logueado
        }
        public IActionResult Login(string userId)
        {
            // Aquí se almacena el ID de usuario en una cookie
            Response.Cookies.Append("UserId", userId, new CookieOptions
            {
                Expires = DateTime.Now.AddDays(1), // Establecer la duración de la cookie
                HttpOnly = true, // La cookie solo puede ser leída por el servidor
                SameSite = SameSiteMode.Strict // Puedes usar SameSite para restringir cómo se envía la cookie
            });

            return RedirectToAction("Index", "Home");
        }
        public IActionResult Create()
        {

            return View();
        }
        public IActionResult Index()
        {

            return View();
        }
        // Acción para manejar el inicio de sesión manual
        public IActionResult InicioSesion(string contrasena, string nick)
        {
            try
            {
                // Buscar el jugador en la base de datos
                Jugador usuario = new Jugador().Validar(nick, contrasena);

                // Verificar que el usuario existe y las credenciales son correctas
                if (usuario == null || string.IsNullOrEmpty(usuario.Usuario))
                {
                    TempData["Error"] = "Usuario o Contraseña Incorrectos.";
                    return RedirectToAction("VLogin", "Login");
                }

                // Si las credenciales son correctas, guardar la cookie de sesión
                Response.Cookies.Append("UserId", usuario.IdJugador.ToString(), new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true
                }); 
                Response.Cookies.Append("UserName", usuario.Usuario, new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true
                });
                
                // Redirigir al usuario a la página principal
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Correo o Contraseña Incorrectos.";
                return RedirectToAction("VLogin", "Login");
            }
        }
        // Acción para registrar un nuevo usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        // Acción para cerrar sesión de usuario
        public IActionResult CerrarSesion()
        {
            Response.Cookies.Delete("UserId");
            return RedirectToAction("VLogin", "Login");
        }
        public ActionResult Registrar()
        {

            return View();
        }
       

    }
}
