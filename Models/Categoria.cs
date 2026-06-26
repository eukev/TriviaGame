

using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using Npgsql;

namespace Trivia.Models
{
    public class Categoria:Conexion
    {
        //[ForeignKey("id_categoria")]
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; }
        //public virtual Categoria Pregunta { get; set; }
        public Categoria() { }

    public Categoria(int Id, string nombre)
        {
            IdCategoria = Id;
            NombreCategoria = nombre;

        }//end categoria
    public void AddCategoria(Categoria categoria)
        {
            try
            {
                const string SQL = "INSERT INTO categoria (nom_categoria) values(:nom);";
                List<NpgsqlParameter> lst = new List<NpgsqlParameter>();

                NpgsqlParameter Paramnom = new NpgsqlParameter(":nom", categoria.NombreCategoria);
                lst.Add(Paramnom);
                GetQuery(SQL,lst);
                
                
            }//end try
            catch (Exception e)
            {
                throw new ApplicationException("Error al añadir una nueva categoria",e);
            }//end catch
        }//end add

        public Categoria GetCategoriaById(int id)
        {
            const string sql = "SELECT * FROM categoria WHERE id_categoria = :id;";
            NpgsqlParameter ParamId = new NpgsqlParameter(":id",id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId};
            DataTable tabla = GetQuery(sql, lst);
            if (tabla.Rows.Count < 1) return new Categoria();
            foreach (DataRow row in tabla.Rows)
            {
                Categoria cate = new Categoria();
                cate.IdCategoria = (int)row["id_categoria"];
                cate.NombreCategoria = (string)row["nom_categoria"];
                return cate;
            }
            return new Categoria();
        }//end getid



        public void EditCategoria(Categoria categoria)
        {
            const string SQL = "UPDATE categoria set nom_categoria=:nom WHERE id_categoria=:id;";

            NpgsqlParameter ParamId = new NpgsqlParameter(":id", categoria.IdCategoria);
            NpgsqlParameter ParamNom = new NpgsqlParameter(":nom",categoria.NombreCategoria);

            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { ParamId,ParamNom};
            GetQuery(SQL, lst);
        }//end edit
        
        public void DeleteCategoria(int id)
        {
            const string sql = "DELETE FROM categoria WHERE id_categoria = :id;";
            NpgsqlParameter paramId = new NpgsqlParameter(":id",id);
            List<NpgsqlParameter> lst = new List<NpgsqlParameter>() { paramId };
            GetQuery(sql,lst);
        }//end Delete

        public List<Categoria> GetCategorias()
        {
            const string sql = "SELECT * FROM categoria ORDER BY id_categoria ASC;";
            DataTable tabla = GetQuery(sql);
            List<Categoria> lst = new List<Categoria>();
            if (tabla.Rows.Count < 1) return lst;
            foreach (DataRow fila in tabla.Rows)
            {
                lst.Add(new Categoria(
                    (int)fila["id_categoria"],
                    (string)fila["nom_categoria"]));
            }
            return lst;
        }
    }//end class
}//end namespace
