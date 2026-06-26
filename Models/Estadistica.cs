using Npgsql;
using System.Data;
using Trivia.Models;

namespace Trivia.Models
{
    public class Estadistica:Conexion
    {
        public int IdEstadistica { get; set; }
        public int IdJugador { get; set; }
        public int Puntaje { get; set; }
        public Estadistica() { }
        public Estadistica(int idEstadistica, int idJugador, int puntaje)
        {
            IdEstadistica = idEstadistica;
            IdJugador = idJugador;
            Puntaje = puntaje;
        }
        public Estadistica EstaById(int id)
        {
            const string sql = "SELECT * FROM estadistica WHERE id_estadistica = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new Estadistica();
            foreach (DataRow row in tabla.Rows)
            {
                Estadistica op = new Estadistica();
                op.IdEstadistica = (int)row["id_estadistica"];
                op.IdJugador = (int)row["id_jugador"];
                op.Puntaje = (int)row["puntaje_global"];
                return op;
            }
            return new Estadistica();
        }//end ByID

        public Estadistica byPlayer(int id)
        {
            const string sql = "SELECT * FROM estadistica WHERE id_jugador = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return null;
            foreach (DataRow row in tabla.Rows)
            {
                Estadistica op = new Estadistica();
                op.IdEstadistica = (int)row["id_estadistica"];
                op.IdJugador = (int)row["id_jugador"];
                op.Puntaje = (int)row["puntaje_global"];
                return op;
            }
            return new Estadistica();
        }//end ByID
        public List<Estadistica> GetEstadisticas()//para conocer el ranking
        {
            const string sql = "SELECT * FROM estadistica ORDER BY puntaje_global desc LIMIT 5;";
            DataTable tabla = GetQuery(sql);
            List<Estadistica> lst = new List<Estadistica>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Estadistica(
                    (int)fila["id_estadistica"],
                    (int)fila["id_jugador"],
                    (int)fila["puntaje_global"]));
            }
            return lst;
        }//end GetEstadisticas
        public void AddEstadistica(Estadistica estadistica)
        {
            try
            {
                const string sql = "INSERT INTO estadistica (id_jugador,puntaje_global)VALUES(:id,:pg);";

                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamId = new NpgsqlParameter(":id", estadistica.IdJugador);
                NpgsqlParameter ParamP = new NpgsqlParameter(":pg", estadistica.Puntaje);
                lst.Add(ParamId);
                lst.Add(ParamP);
                GetQuery(sql, lst);

            }
            catch (Exception e)
            {
                throw new ApplicationException("falla", e);
            }
        }//end estadistica

        public void add(int jugaor, int punt)
        {
            try
            {
                const string sql = "INSERT INTO estadistica (id_jugador,puntaje_global)VALUES(:id,:pg);";

                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamId = new NpgsqlParameter(":id", jugaor);
                NpgsqlParameter ParamP = new NpgsqlParameter(":pg", punt);
                lst.Add(ParamId);
                lst.Add(ParamP);
                GetQuery(sql, lst);

            }
            catch (Exception e)
            {
                throw new ApplicationException("falla", e);
            }
        }//end estadistica
        public void EditEstadistica(Estadistica es)
        {
            const string sql = "UPDATE estadistica SET id_jugador=:idp,puntaje_global=:pg WHERE id_estadistica=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", es.IdEstadistica);
            NpgsqlParameter ParamIdp = new NpgsqlParameter(":idp", es.IdJugador);
            NpgsqlParameter ParamPG = new NpgsqlParameter(":pg", es.Puntaje);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamIdp, ParamPG };
            GetQuery(sql, lst);
        }//end edit

        public void EditPuntajePartida(Estadistica es)
        {
            const string sql = "UPDATE estadistica puntaje_global=:pg WHERE id_jugador=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", es.IdJugador);
            NpgsqlParameter ParamPG = new NpgsqlParameter(":pg", es.Puntaje);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamPG };
            GetQuery(sql, lst);
        }//end edit
        public void DeleteEsta(int id)
        {
            const string sql = "DELETE FROM estadistica WHERE id_estadistica = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            GetQuery(sql, lst);
        }//end delete
    }
}
