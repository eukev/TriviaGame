using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Npgsql;
namespace Trivia.Models
{
    public class Jugador:Conexion
    {
    public int IdJugador { get; set; }
    public string Usuario { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string FechaRegistro { get; set; }
    public string ConfirmarPassword { get; set; }
    public Jugador() { }

    public Jugador(int id,string user, string email,string pass,string fecha)
        {
            IdJugador = id;
            Usuario = user;
            Email = email;
            Password = pass;
            FechaRegistro = fecha;
        }//end jugador

    public void AddJugador(Jugador player)
        {
            try
            {
                
                const string sql = "INSERT INTO jugador (usuario,email,password,fecha_registro)VALUES(:user,:email,:pass,now());";
                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamUser = new NpgsqlParameter(":user",player.Usuario);
                NpgsqlParameter ParamEmail = new NpgsqlParameter(":email", player.Email);
                NpgsqlParameter ParamPass = new NpgsqlParameter(":pass", player.Password);

                lst.Add(ParamUser);
                lst.Add(ParamEmail);
                lst.Add(ParamPass);
                GetQuery(sql,lst);


            }//end try
            catch (Exception e)
            {
                throw new ApplicationException("ERROr",e);
            }//end catch
        }//end addJUgador

        public Jugador GetJugadorById(int id)
        {
            const string sql = "SELECT * FROM jugador WHERE id_jugador =:id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id",id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            DataTable tabla = GetQuery(sql,lst);
            if (tabla.Rows.Count < 1) return new Jugador();
            foreach(DataRow row in tabla.Rows)
            {
                Jugador player = new Jugador();
                player.IdJugador = (int)row["id_jugador"];
                player.Usuario = (string)row["usuario"];
                player.Email = (string)row["email"];
                player.Password = (string)row["password"];
                player.FechaRegistro = row.Field<DateTime?>("fecha_registro")?.ToString("yyyy-MM-dd HH:mm:ss") ?? "sin fecha";
                return player;
            }
            return new Jugador();
        }//end GetId

        public Jugador GetJugadorByMail(string mail)
        {
            const string sql = "SELECT * FROM jugador WHERE email =:mail;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":mail", mail);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return null;
            foreach (DataRow row in tabla.Rows)
            {
                Jugador player = new Jugador();
                player.IdJugador = (int)row["id_jugador"];
                player.Usuario = (string)row["usuario"];
                player.Email = (string)row["email"];
                player.Password = (string)row["password"];
                player.FechaRegistro = row.Field<DateTime?>("fecha_registro")?.ToString("yyyy-MM-dd HH:mm:ss") ?? "sin fecha";
                return player;
            }
            return new Jugador();
        }//end GetId
        public void EditJugador(Jugador player)
        {
            const string SQL = "UPDATE jugador SET usuario =:user,email=:mail,password=:pass WHERE id_jugador =:id;";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id",player.IdJugador);
            NpgsqlParameter ParamUser = new NpgsqlParameter(":user", player.Usuario);
            NpgsqlParameter ParamEmail = new NpgsqlParameter(":mail", player.Email);
            NpgsqlParameter ParamPass = new NpgsqlParameter(":pass", player.Password);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamUser, ParamEmail, ParamPass };
            GetQuery(SQL,lst);
        }//end Edit



        public void DeleteJugador(int id)
        {
            const string sql = "DELETE FROM jugador WHERE id_jugador = :id;";
            NpgsqlParameter paramId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { paramId };
            GetQuery(sql, lst);
        }//end Delete

        public List<Jugador> GetJugadores()
        {
            const string sql = "SELECT * FROM jugador ORDER BY id_jugador ASC;";
            DataTable tabla = GetQuery(sql);
            List<Jugador> lst = new List<Jugador>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Jugador(
                    (int)fila["id_jugador"],
                    (string)fila["usuario"],
                    (string)fila["email"],
                    (string)fila["password"],
                    fila.Field<DateTime?>("fecha_registro")?.ToString("yyyy-MM-dd HH:mm:ss") ??"sin fecha"));

            }
            return lst;
        }//end GetJugador
        public Jugador GetJugadorByUsernameOrEmail(string user, string email)
        {
            const string sql = "SELECT * FROM jugador WHERE usuario = :user OR email = :mail;";
            NpgsqlParameter paramUser = new NpgsqlParameter(":user", user);
            NpgsqlParameter paramEmail = new NpgsqlParameter(":mail", email);

            List<NpgsqlParameter> parameters = new List<NpgsqlParameter> { paramUser, paramEmail };
            DataTable tabla = GetQuery(sql, parameters);

            List<Jugador> lst = new List<Jugador>();

            if (tabla.Rows.Count < 1) return null;
             foreach (DataRow row in tabla.Rows)
            {
                Jugador player = new Jugador();
                player.IdJugador = (int)row["id_jugador"];
                player.Usuario = (string)row["usuario"];
                player.Email = (string)row["email"];
                player.Password = (string)row["password"];
                player.FechaRegistro = row.Field<DateTime?>("fecha_registro")?.ToString("yyyy-MM-dd HH:mm:ss") ?? "sin fecha";
                return player;
            }
            return new Jugador();
        }//end GetJugador
        public Jugador Validar(string usuario, string password)
        {
            const string sql = "SELECT * FROM jugador WHERE usuario = :user;";

            NpgsqlParameter paramUser = new NpgsqlParameter(":user", usuario);

            List<NpgsqlParameter> parameters = new List<NpgsqlParameter> { paramUser };
            DataTable tabla = GetQuery(sql, parameters);

            if (tabla.Rows.Count < 1)
            {
                return null;
            }


            DataRow row = tabla.Rows[0];
            string storedPassword = (string)row["password"];

            // Verificar si la contraseña es correcta
            if (BCrypt.Net.BCrypt.Verify(password, storedPassword))
            {
                return new Jugador
                {
                    IdJugador = (int)row["id_jugador"],
                    Usuario = (string)row["usuario"],
                    Email = (string)row["email"],
                    Password = (string)row["password"]
                };
            }
            return null; // Si la contraseña no coincide

        }//endCredentials

    }//end class
}//end namespace
