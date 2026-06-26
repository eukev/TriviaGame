using Microsoft.AspNetCore.Mvc;
using Trivia.Models;
using Trivia.Services;

namespace Trivia.Controllers
{
    public class EmailController : Controller
    {
        private readonly EmailService _emailService;
        public EmailController(EmailService email)
        {
            _emailService = email;
        }
       [HttpPost]
       public async Task<IActionResult> SendEmail(string toEmail, string subject)
        {
            if (ModelState.IsValid)
            {
                Jugador jugador = new Jugador();

                jugador = jugador.GetJugadorByMail(toEmail);
                var message = jugador.Password;
                await _emailService.SendEmailAsync(toEmail,subject,message);
                return RedirectToAction("VLogin", "Login");
            }
            return View();
        }
        public IActionResult SendEmail()
        {
            return View();
        }

    }
}
