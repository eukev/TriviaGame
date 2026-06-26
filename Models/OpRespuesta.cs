using System.Data;
using Npgsql;
namespace Trivia.Models
{
    public class OpRespuesta : Conexion
    {
        public int IdRespuesta {  get; set; }
        public int IdPregunta {  get; set; }
        public string Respuesta { get; set; }
        public bool EsCorrecta { get; set; }

        public OpRespuesta() { }

        public OpRespuesta(int idres, int idpregunta, string res, bool correcta)
        {
            IdRespuesta = idres;
            IdPregunta = idpregunta;
            Respuesta = res;
            EsCorrecta = correcta;
        }//Constructor Respuesta

        public OpRespuesta ResById(int id)
        {
            const string sql = "SELECT * FROM opcionrespuesta WHERE id_op_respuesta = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new OpRespuesta();
            foreach (DataRow row in tabla.Rows)
            {
                OpRespuesta op = new OpRespuesta();
               op.IdRespuesta = (int)row["id_op_respuesta"];
               op.IdPregunta = (int)row["id_pregunta"];
               op.Respuesta = (string)row["respuesta"];
                op.EsCorrecta = (bool)row["es_correcta"];
                return op;
            }
            return new OpRespuesta();
        }//end ById
        public List<OpRespuesta> GetRespuestas()
        {
            const string sql = "SELECT * FROM opcionrespuesta order by id_op_respuesta ASC;";
            DataTable tabla = GetQuery(sql);
            List<OpRespuesta> lst = new List<OpRespuesta>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new OpRespuesta(
                    (int)fila["id_op_respuesta"],
                    (int)fila["id_pregunta"],
                    (string)fila["respuesta"],
                    (bool)fila["es_correcta"]));
            }
            return lst;
        }//end GetRespuesta
        public void AddRespuesta(OpRespuesta opres)
        {
            try
            {
                const string sql = "INSERT INTO opcionrespuesta (id_pregunta,respuesta,es_correcta)VALUES(:idp,:res,:escorrecta);";

                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamId = new NpgsqlParameter(":idp",opres.IdPregunta);
                NpgsqlParameter ParamRes = new NpgsqlParameter(":res", opres.Respuesta);
                NpgsqlParameter ParamCorrect = new NpgsqlParameter(":escorrecta", opres.EsCorrecta);
                lst.Add(ParamId);
                lst.Add(ParamRes);
                lst.Add(ParamCorrect);
                GetQuery(sql,lst);

            } catch (Exception e)
            {
                throw new ApplicationException("falla", e);
            }
        }//end AddRespuesta
        public void EditRespuestas(OpRespuesta opres)
        {
            const string sql = "UPDATE opcionrespuesta SET id_pregunta=:idp,respuesta=:res,es_correcta=:correcta WHERE id_op_respuesta=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", opres.IdRespuesta);
            NpgsqlParameter ParamIdpregunta= new NpgsqlParameter(":idp", opres.IdPregunta);
            NpgsqlParameter ParamRes = new NpgsqlParameter(":res", opres.Respuesta);
            NpgsqlParameter ParamCorrecta = new NpgsqlParameter(":correcta", opres.EsCorrecta);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamIdpregunta, ParamRes, ParamCorrecta };
            GetQuery(sql, lst);
        }//end EditRespuestas
        public void DeleteRespuesta(int id)
        {
            const string sql = "DELETE FROM opcionrespuesta WHERE id_op_respuesta = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id", id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId };
            GetQuery(sql, lst);
        }//end Delete
        public OpRespuesta ResByIdGame(int idRespuesta)
        {
            //  consulta para obtener la respuesta por ID
            string sql = "SELECT * FROM opcionrespuesta WHERE id_op_respuesta = @idRespuesta";
            var parameters = new List<NpgsqlParameter>
    {
        new NpgsqlParameter("@idRespuesta", idRespuesta)
    };
            var result = GetQuery(sql, parameters);

            if (result.Rows.Count > 0)
            {
                // Extrae la respuesta
                return new OpRespuesta
                {
                    IdRespuesta = (int)result.Rows[0]["id_op_respuesta"],
                    Respuesta = result.Rows[0]["respuesta"].ToString(),
                    EsCorrecta = (bool)result.Rows[0]["es_correcta"]
                };
            }
            return null;
        }
    }
}
