using Npgsql;
using System.Data;

namespace Trivia.Models
{
    public class Conexion
    {
        private string strConexion;

        protected Conexion()
        {
            strConexion = "Server=localhost;Username=postgres;Database=trivia;Password=root";
        }
        public Conexion(string connectionString)
        {
            strConexion = connectionString;
        }
        protected DataTable GetQuery(string sql)
        {
            DataTable tabla = new DataTable();
            NpgsqlDataAdapter adaptador = new NpgsqlDataAdapter();

            try
            {
                using NpgsqlConnection _con = new NpgsqlConnection();
                _con.ConnectionString = strConexion;
                _con.Open();

                using NpgsqlCommand comando = new NpgsqlCommand();
                comando.Connection = _con;
                comando.CommandText = sql;
                adaptador.SelectCommand = comando;

                using NpgsqlDataReader lector = comando.ExecuteReader();
                if (lector.HasRows)
                {
                    tabla.Load(lector);
                }
                lector.Close();
                _con.Close();
            }
            catch(Exception e)
            {
                System.Console.WriteLine(e.Message);
            }
            return tabla;
        }


        protected DataTable GetQuery(string sql, List<NpgsqlParameter> parametros)
        {
            DataTable tabla = new DataTable();
            NpgsqlDataAdapter adaptador = new NpgsqlDataAdapter();
            using (NpgsqlConnection _con = new NpgsqlConnection())
            {
                _con.ConnectionString = strConexion;
                _con.Open();

                using (NpgsqlCommand comando = new NpgsqlCommand())
                {
                    try
                    {
                        comando.Connection = _con;
                        comando.CommandText = sql;
                        comando.Parameters.Clear();
                        foreach (NpgsqlParameter param in parametros)
                        {
                            comando.Parameters.Add(param);
                        }
                        adaptador.SelectCommand = comando;
                        adaptador.Fill(tabla);
                    }
                    catch (Exception e)
                    {
                        System.Console.WriteLine(e.Message);
                    }
                }
                _con.Close();
            }
            return tabla;
        }

    }
}
