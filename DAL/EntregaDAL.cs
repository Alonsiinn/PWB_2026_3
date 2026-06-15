using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BE;
using Servicios;


/// <summary>
/// Acceso a datos de la tabla Entrega.
/// </summary>
namespace DAL
{
    public class EntregaDAL
    {
        SqlConector connector;

        public EntregaDAL()
        {
            connector = new SqlConector();
        }

        public void Insertar(Entrega entrega)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"INSERT INTO Entrega (ID_Reserva, ID_Responsable, Url, Observaciones, Fecha)
                  VALUES (@reserva, @responsable, @url, @obs, @fecha)", conn);
                cmd.Parameters.AddWithValue("@reserva", entrega.IdReserva);
                cmd.Parameters.AddWithValue("@responsable", entrega.IdResponsable);
                cmd.Parameters.AddWithValue("@url", entrega.Url);
                cmd.Parameters.AddWithValue("@obs", (object)entrega.Observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@fecha", entrega.Fecha);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Entrega> DevolverPorReserva(int idReserva)
        {
            List<Entrega> entregas = new List<Entrega>();
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT e.ID_Entrega, e.ID_Reserva, e.ID_Responsable, e.Url, e.Observaciones, e.Fecha,
                         u.Username AS NombreResponsable
                  FROM Entrega e
                  INNER JOIN Usuario u ON u.ID_User = e.ID_Responsable
                  WHERE e.ID_Reserva = @reserva
                  ORDER BY e.Fecha DESC", conn);
                cmd.Parameters.AddWithValue("@reserva", idReserva);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        entregas.Add(new Entrega
                        {
                            Id = Convert.ToInt32(reader["ID_Entrega"]),
                            IdReserva = Convert.ToInt32(reader["ID_Reserva"]),
                            IdResponsable = Convert.ToInt32(reader["ID_Responsable"]),
                            Url = reader["Url"].ToString(),
                            Observaciones = reader["Observaciones"] == DBNull.Value ? "" : reader["Observaciones"].ToString(),
                            Fecha = Convert.ToDateTime(reader["Fecha"]),
                            NombreResponsable = reader["NombreResponsable"].ToString()
                        });
                    }
                }
            }
            return entregas;
        }
    }

}
