using Npgsql;
using System.Data;
using Trivia.Models;
namespace Trivia.Models
{
    public class Resultado:Conexion
    {
        public int IdPregunta { get; set; }
        public int IdRespuestaRes { get; set; }
        public int IdPartida { get; set; }

        public Resultado() { }
        public Resultado(int idPregunta, int idRespuesta, int idPartida)
        {
            IdPregunta = idPregunta;
            IdRespuestaRes = idRespuesta;
            IdPartida = idPartida;
        }
        public List<Resultado> GetResultados()
        {
            const string sql = "SELECT * FROM resultado order by id_partida ASC;";
            DataTable tabla = GetQuery(sql);
            List<Resultado> lst = new List<Resultado>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Resultado(
                    (int)fila["id_pregunta"],
                    (int)fila["id_op_respuesta"],
                    (int)fila["id_partida"]));
            }
            return lst;
        }//end getresultados
        public Resultado GetResultadoById(int id)
        {
            const string sql = "SELECT * FROM resultado WHERE id_partida = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new Resultado();
            foreach (DataRow row in tabla.Rows)
            {
                Resultado p = new Resultado();
                p.IdPregunta = (int)row["id_pregunta"];
                p.IdRespuestaRes = (int)row["id_op_respuesta"];
                p.IdPartida = (int)row["id_partida"];
                return p;
            }
            return new Resultado();
        }//end GetByID
        public void AddResultado(Resultado R)
        {
            try
            {
                //sentecnia parar insertar en bd
                const string sql = "INSERT INTO resultado (id_pregunta,id_op_respuesta,id_partida)VALUES(:idp,:res,:id);";

                //
                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamPregunta = new NpgsqlParameter(":idp", R.IdPregunta);
                NpgsqlParameter ParamRespuesta = new NpgsqlParameter(":res", R.IdRespuestaRes);
                NpgsqlParameter ParamPartida = new NpgsqlParameter(":id", R.IdPartida);
                lst.Add(ParamPregunta);
                lst.Add(ParamRespuesta);
                lst.Add(ParamPartida);
                GetQuery(sql, lst);
            }//end try
            catch (Exception ex)
            {
                throw new ApplicationException("falla", ex);
            }//end Cathcv
        }//end addres
        public void EditResultado(Resultado res)
        {
            const string sql = "UPDATE resultado SET id_pregunta=:idp,id_op_respuesta=:res WHERE id_partida=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", res.IdPartida);
            NpgsqlParameter ParamIdP = new NpgsqlParameter(":idp", res.IdPregunta);
            NpgsqlParameter ParamRespuesta = new NpgsqlParameter(":res", res.IdRespuestaRes);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamIdP, ParamRespuesta };
            GetQuery(sql, lst);
        }//end Edit
        public void DeleteResultado(int id) {
            const string sql = "DELETE FROM resultado WHERE id_partida = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            GetQuery(sql, lst);
        }//end delete
        public void AddResulGame(Resultado resultado)
        {
            string sql = "INSERT INTO resultado (id_pregunta, id_op_respuesta, id_partida) VALUES (@IdPregunta, @IdOpRespuesta, @IdPartida)";
            List<NpgsqlParameter> parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("@IdPregunta", resultado.IdPregunta),
            new NpgsqlParameter("@IdOpRespuesta", resultado.IdRespuestaRes),
            new NpgsqlParameter("@IdPartida", resultado.IdPartida)
        };

            // Ejecuta la consulta para insertar el resultado en la base de datos
            GetQuery(sql, parameters);
        }


    }
}
