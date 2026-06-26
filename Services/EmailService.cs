using SendGrid;
using SendGrid.Helpers.Mail;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Security.Permissions;
using NuGet.Versioning;

namespace Trivia.Services
{
    public class EmailService
    {
        private readonly string _sendGridApiKey;
        public EmailService(IConfiguration configuration)
        {
            _sendGridApiKey = configuration["SendGrid:ApiKey"];//Clave api que se obtiene desde el cofigJson
        }

        public async Task SendEmailAsync(string tomail, string subject, string message)
        {
            var client = new SendGridClient(_sendGridApiKey);
            var from = new EmailAddress("eukev111@gmail.com","Trivia");//correo del remitente
            var to = new EmailAddress(tomail,"");//destinario
            var plainTextContent = message;
            var htmlContent = $"<p>Tu password es:{message}</p>";
            var msg = MailHelper.CreateSingleEmail(from, to, subject,plainTextContent,htmlContent);//crea ek mensaje
            var response = await client.SendEmailAsync(msg);//envai el mail
        }
    }
}
