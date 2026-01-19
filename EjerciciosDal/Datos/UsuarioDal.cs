using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using EjercicioObj.Entidades;

namespace Datos
{
    public class UsuarioDAL
    {
        string connectionString = "Server=citara.testaviatur.local;Database=FABIAN;User Id=prueba_net;Password=pruebas;";

        public void CrearUsuario(Usuario u)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_CrearEjercicio", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", u.Apellido);
                cmd.Parameters.AddWithValue("@Ciudad", u.Ciudad);
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Correo", u.Correo);
                cmd.Parameters.AddWithValue("@Edad", u.Edad);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Usuario> ListarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarEjercicios", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Usuario u = new Usuario();
                    u.Id = (int)reader["Id"];
                    u.Nombre = reader["Nombre"].ToString();
                    u.Apellido = reader["Apellido"].ToString();
                    u.Ciudad = reader["Ciudad"].ToString();
                    u.Telefono = reader["Telefono"].ToString();
                    u.Correo = reader["Correo"].ToString();
                    u.Edad = (int)reader["Edad"];
                    u.Estado = (bool)reader["Estado"];

                    lista.Add(u);
                }
            }

            return lista;
        }

        public void ActualizarUsuario(Usuario u)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ModificarEjercicio", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", u.Id);
                cmd.Parameters.AddWithValue("@Nombre", u.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", u.Apellido);
                cmd.Parameters.AddWithValue("@Ciudad", u.Ciudad);
                cmd.Parameters.AddWithValue("@Telefono", u.Telefono);
                cmd.Parameters.AddWithValue("@Correo", u.Correo);
                cmd.Parameters.AddWithValue("@Edad", u.Edad);
                cmd.Parameters.AddWithValue("@Estado", u.Estado);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarUsuario(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarEjercicio", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}



