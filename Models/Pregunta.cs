using System.CodeDom;
using System.Data;
using Npgsql;

namespace Trivia.Models
{
    public class Pregunta : Conexion
    {
        public int IdPregunta { get; set; }
        public int IdCategoria { get; set; }
        public string _Pregunta { get; set; }
        public List<OpRespuesta> Opciones { get; set; } = new List<OpRespuesta>();
        public string? TextoPregunta { get; internal set; }

        // Método para obtener preguntas con o sin categoría
        public List<Pregunta> GetPreguntas(int? categoriaId = null, int numeroDePreguntas = 10)//definiendo el numero de preguntas como 10
        {
            string sql = categoriaId == null
                ? "SELECT * FROM pregunta"
                : "SELECT * FROM pregunta WHERE id_categoria = :categoriaId order by RANDOM();";// obtinene preguintas de manera aleatoria "SELECT * FROM pregunta WHERE id_categoria = :categoriaId";

            var parametros = new List<NpgsqlParameter>();
            if (categoriaId != null)
            {
                parametros.Add(new NpgsqlParameter(":categoriaId", categoriaId));
            }

            DataTable preguntasTable = GetQuery(sql, parametros);
            List<Pregunta> preguntas = new List<Pregunta>();

            foreach (DataRow row in preguntasTable.Rows)
            {
                preguntas.Add(new Pregunta
                {
                    IdPregunta = Convert.ToInt32(row["id_pregunta"]),
                    IdCategoria = Convert.ToInt32(row["id_categoria"]),
                    _Pregunta = row["pregunta"].ToString()
                });
            }

            // Limitar el número de preguntas a 10 
            preguntas = preguntas.Take(numeroDePreguntas).ToList();

            // Obtener opciones para cada pregunta
            foreach (var pregunta in preguntas)
            {
                pregunta.Opciones = GetOpciones(pregunta.IdPregunta);
            }

            return preguntas;
        }

        // Método para obtener las opciones de respuesta de una pregunta
        public List<OpRespuesta> GetOpciones(int idPregunta)
        {
            const string sql = "SELECT * FROM opcionrespuesta WHERE id_pregunta = :idPregunta";
            var parametrosOpciones = new List<NpgsqlParameter>
        {
            new NpgsqlParameter(":idPregunta", idPregunta)
        };

            DataTable opcionesTable = GetQuery(sql, parametrosOpciones);
            List<OpRespuesta> opciones = new List<OpRespuesta>();

            foreach (DataRow row in opcionesTable.Rows)
            {
                opciones.Add(new OpRespuesta
                {
                    IdRespuesta = Convert.ToInt32(row["id_op_respuesta"]),
                    IdPregunta = Convert.ToInt32(row["id_pregunta"]),
                    Respuesta = row["respuesta"].ToString(),
                    EsCorrecta = Convert.ToBoolean(row["es_correcta"])
                    
                });
            }

            return opciones;
        }

        public Pregunta() { }

        public Pregunta(int idpregunta,int idcategoria,string pregunta)
        {
            IdPregunta = idpregunta;
            IdCategoria = idcategoria;
            _Pregunta = pregunta;
        }//constructor pregunta

        public void AddPregunta(Pregunta pregunta)
        {
            try
            {
                //sentecnia parar insertar en bd
                const string sql = "INSERT INTO pregunta (id_categoria,pregunta)VALUES(:idc,:question);";

                //
                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();
                NpgsqlParameter ParamCategoria = new NpgsqlParameter(":idc", pregunta.IdCategoria);
                NpgsqlParameter ParamPregunta = new NpgsqlParameter(":question", pregunta._Pregunta);
                lst.Add(ParamCategoria);
                lst.Add(ParamPregunta);
                GetQuery(sql,lst);
            }//end try
            catch (Exception ex)
            {
                throw new ApplicationException("falla", ex);
            }//end Cathcv
        }//end addpregunta

        public Pregunta PreguntaById(int id)
        {
            const string sql = "SELECT * FROM pregunta WHERE id_pregunta = :id;";
            NpgsqlParameter ParamdId = new NpgsqlParameter(":id",id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter> { ParamdId };
            DataTable tabla = GetQuery(sql,lst);
            if (tabla.Rows.Count < 1) return new Pregunta();
            foreach (DataRow row in tabla.Rows)
            {
                Pregunta p = new Pregunta();
                p.IdPregunta = (int)row["id_pregunta"];
                p.IdCategoria = (int)row["id_categoria"];
                p._Pregunta = (string)row["pregunta"];
                return p;
            }
            return new Pregunta();
        }//end GetById

        public List<Pregunta> GetPreguntas()
        {
            const string sql = "SELECT * FROM pregunta order by id_pregunta ASC;";
            DataTable tabla = GetQuery(sql);
            List<Pregunta> lst = new List<Pregunta>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Pregunta(
                    (int)fila["id_pregunta"],
                    (int)fila["id_categoria"],
                    (string)fila["pregunta"]));
            }
            return lst;
        }//end GetPreguntas

        public void EditPregunta(Pregunta pregunta)
        {
            const string sql = "UPDATE pregunta SET id_categoria=:idc,pregunta=:quest WHERE id_pregunta=:id";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", pregunta.IdPregunta);
            NpgsqlParameter ParamIdcategoria = new NpgsqlParameter(":idc", pregunta.IdCategoria);
            NpgsqlParameter ParamQuestion = new NpgsqlParameter(":quest", pregunta._Pregunta);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId, ParamIdcategoria, ParamQuestion };
            GetQuery(sql, lst);
        }//end edit

        public void DeletePregunta(int id)
        {
            const string sql = "DELETE FROM pregunta WHERE id_pregunta = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id",id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId};
            GetQuery(sql, lst);

        }//end delete
        public void GetPreguntaByIdCategoria()
        {
            const string sql = "SELECT * FROM pregunta WHERE id_categoria = :categoriaId";

        }
        public void AddPartidaGame(Partida partida)
        {
            string sql = "INSERT INTO partida (id_jugador, total) VALUES (@IdJugador, @Total) RETURNING id_partida";
            List<NpgsqlParameter> parameters = new List<NpgsqlParameter>
        {
            new NpgsqlParameter("@IdJugador", partida.IdJugador),
            new NpgsqlParameter("@Total", partida.Total)
        };

            //Ejecuta la consulta y recupera el ID generado.
    var result = GetQuery(sql, parameters);

            if (result.Rows.Count > 0)
            {
                // Asigna el IdPartida al objeto Partida
                partida.IdPartida = (int)result.Rows[0]["id_partida"];
            }

        }

    }//end class

}//end namespace
