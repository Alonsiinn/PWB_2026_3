using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BE;
using Servicios;

namespace DAL
{
    /// <summary>
    /// Acceso a datos de la tabla Servicio.
    /// </summary>
    public class ServicioDAL
    {
        SqlConector connector;

        public ServicioDAL()
        {
            connector = new SqlConector();
        }

        public List<Servicio> DevolverTodos()
        {
            List<Servicio> servicios = new List<Servicio>();

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT ID_Servicio, Nombre, Descripcion, Duracion, Precio FROM Servicio ORDER BY Precio", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        servicios.Add(LeerServicio(reader));
                    }
                }
            }
            return servicios;
        }

        public Servicio BuscarPorId(int id)
        {
            Servicio servicio = null;

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "SELECT ID_Servicio, Nombre, Descripcion, Duracion, Precio FROM Servicio WHERE ID_Servicio = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        servicio = LeerServicio(reader);
                    }
                }
            }
            return servicio;
        }

        private Servicio LeerServicio(SqlDataReader reader)
        {
            return new Servicio(
                Convert.ToInt32(reader["ID_Servicio"]),
                reader["Nombre"].ToString(),
                reader["Descripcion"].ToString(),
                reader["Duracion"].ToString(),
                Convert.ToDecimal(reader["Precio"]));
        }
    }
}