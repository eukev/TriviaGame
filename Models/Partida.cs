using Npgsql;
using System.Data;
namespace Trivia.Models
{
    public class Partida:Conexion
    {
        public int IdPartida { get; set; }
        public int IdJugador { get; set; }
        public int Total {  get; set; }

        public Partida() { }
        public Partida(int idPartida, int idJugador, int total)
        {
            IdPartida = idPartida;
            IdJugador = idJugador;
            Total = total;
        }//constructor partida

        //obtener partida by id
        public Partida GetPartidaByid(int id)
        {
            const string sql = "SELECT * FROM partida WHERE id_partida = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new Partida();
            foreach (DataRow row in tabla.Rows)
            {
                Partida p = new Partida();
                p.IdPartida = (int)row["id_partida"];
                p.IdJugador = (int)row["id_jugador"];
                p.Total = (int)row["total"];
                return p;
            }
            return new Partida();
        }//end ById


        //obtener todas las partidas
        public List<Partida> GetPartidas()
        {
            const string sql = "SELECT * FROM partida order by id_partida ASC;";
            DataTable tabla = GetQuery(sql);
            List<Partida> lst = new List<Partida>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Partida(
                    (int)fila["id_partida"],
                    (int)fila["id_jugador"],
                    (int)fila["total"]));
            }
            return lst;
        }//end GetPartidas
        public void AddPartida(Partida p)
        {
            try
            {
                const string sql = "INSERT INTO partida (id_jugador,total)VALUES(:idp,:ttal);";

                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamId = new NpgsqlParameter(":idp", p.IdJugador);
                NpgsqlParameter ParamT = new NpgsqlParameter(":ttal", p.Total);
                lst.Add(ParamId);
                lst.Add(ParamT);
                GetQuery(sql, lst);

            }
            catch (Exception e)
            {
                throw new ApplicationException("falla", e);
            }
        }//end AddPartida
        public void add(int id, int total)
        {
            try
            {
                const string sql = "INSERT INTO partida (id_jugador,total)VALUES(:idp,:ttal);";

                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamId = new NpgsqlParameter(":idp",id);
                NpgsqlParameter ParamT = new NpgsqlParameter(":ttal", total);
                lst.Add(ParamId);
                lst.Add(ParamT);
                GetQuery(sql, lst);

            }
            catch (Exception e)
            {
                throw new ApplicationException("falla", e);
            }
        }//end AddPartida
        public void EditPartida(Partida p)
        {
            const string sql = "UPDATE partida SET id_jugador=:idp,total=:ttal WHERE id_partida=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", p.IdPartida);
            NpgsqlParameter ParamIdJugador = new NpgsqlParameter(":idp", p.IdJugador);
            NpgsqlParameter ParamTotal = new NpgsqlParameter(":ttal", p.Total);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamIdJugador, ParamTotal };
            GetQuery(sql, lst);
        }//end EditPartida
        public void DeletePartida(int id)
        {
            const string sql = "DELETE FROM partida WHERE id_partida = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            GetQuery(sql, lst);
        }//end delete partida
        public void AddPartidaGame(Partida partida)
        {
            const string sql = "INSERT INTO partida (id_jugador, total)VALUES (@idJugador, @total) ;";  // Utilizando RETURNING para obtener el IdPartida generado

            List<NpgsqlParameter> parameters = new List<NpgsqlParameter>
    {
        new NpgsqlParameter("@idJugador", partida.IdJugador),
        new NpgsqlParameter("@total", partida.Total)
    };

            var result = GetQuery(sql, parameters);
        }

        public Partida select(int id)
        {
            const string sql = "SELECT* FROM partida WHERE id_jugador = :id ORDER BY id_partida DESC LIMIT 1;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new Partida();
            foreach (DataRow row in tabla.Rows)
            {
                Partida p = new Partida();
                p.IdPartida = (int)row["id_partida"];
                p.IdJugador = (int)row["id_jugador"];
                p.Total = (int)row["total"];
                return p;
            }
            return new Partida();
        }//end ById
    }
    }

    

