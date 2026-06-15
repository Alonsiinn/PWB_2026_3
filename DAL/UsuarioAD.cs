using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using BE;
using Servicios;

namespace DAL
{
    /// <summary>
    /// Descripción breve de UsuarioAD
    /// </summary>
    public class UsuarioAD
    {
        SqlConector connector;
        public UsuarioAD()
        {
            connector = new SqlConector();
        }
        public Usuario BuscarPorUsername(string username)
        {
            Usuario user = null;

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand("USP_USUARIO_USERNAME", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new Usuario
                            (
                            Convert.ToInt32(reader["ID_User"].ToString()), reader["Username"].ToString(), reader["Password"].ToString()
                            );
                    }
                }

                return user;
            }
        }
        public List<Usuario> DevolverTodos()
        {
            Usuario user = null;
            List<Usuario> LSTUsuarios = new List<Usuario>();
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand("Select * from Usuario", conn);
                cmd.CommandType = System.Data.CommandType.Text;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        user = new Usuario(Convert.ToInt32(reader["ID_User"].ToString()), reader["Username"].ToString(), reader["Password"].ToString());
                        LSTUsuarios.Add(user);
                    }
                }
                return LSTUsuarios;
            }
        }

        // Devuelve los usuarios que tienen asignado un rol determinado (por nombre del permiso).
        // Se usa para listar creadores y editores al asignar una reserva.
        public List<Usuario> DevolverPorRol(string nombreRol)
        {
            List<Usuario> usuarios = new List<Usuario>();
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT u.ID_User, u.Username, u.Password
                  FROM Usuario u
                  INNER JOIN Usuario_Permiso up ON up.ID_User = u.ID_User
                  INNER JOIN Permiso p ON p.ID_Permiso = up.ID_Permiso
                  WHERE p.Nombre = @rol", conn);
                cmd.Parameters.AddWithValue("@rol", nombreRol);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(new Usuario(
                            Convert.ToInt32(reader["ID_User"].ToString()),
                            reader["Username"].ToString(),
                            reader["Password"].ToString()));
                    }
                }
            }
            return usuarios;
        }

        // Devuelve todos los usuarios con el nombre de su rol (para la pantalla de configuracion)
        public List<Usuario> DevolverTodosConRol()
        {
            List<Usuario> usuarios = new List<Usuario>();
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT u.ID_User, u.Username, u.Password, p.Nombre AS Rol
                  FROM Usuario u
                  INNER JOIN Usuario_Permiso up ON up.ID_User = u.ID_User
                  INNER JOIN Permiso p ON p.ID_Permiso = up.ID_Permiso
                  ORDER BY u.Username", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Usuario u = new Usuario(
                            Convert.ToInt32(reader["ID_User"].ToString()),
                            reader["Username"].ToString(),
                            reader["Password"].ToString());
                        u.Rol = new Permiso(reader["Rol"].ToString());
                        usuarios.Add(u);
                    }
                }
            }
            return usuarios;
        }

        // Indica si ya existe un usuario con ese nombre
        public bool Existe(string username)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Usuario WHERE Username = @username", conn);
                cmd.Parameters.AddWithValue("@username", username);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Inserta un usuario nuevo y devuelve el ID generado
        public int Insertar(string username, string password)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Usuario (Username, Password) VALUES (@username, @password); SELECT SCOPE_IDENTITY();", conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Asigna un rol al usuario buscando el permiso por su nombre
        public void AsignarRolPorNombre(int idUser, string nombreRol)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"INSERT INTO Usuario_Permiso (ID_User, ID_Permiso)
                  SELECT @id, ID_Permiso FROM Permiso WHERE Nombre = @rol", conn);
                cmd.Parameters.AddWithValue("@id", idUser);
                cmd.Parameters.AddWithValue("@rol", nombreRol);
                cmd.ExecuteNonQuery();
            }
        }
    }
}