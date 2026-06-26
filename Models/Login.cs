using Npgsql;
using System.Data;
namespace Trivia.Models
{
    public class Login:Conexion
    {
        public string Player {  get; set; }
        public string Password { get; set; }

        
    }
}
