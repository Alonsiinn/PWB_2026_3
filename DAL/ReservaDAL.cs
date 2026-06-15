using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BE;
using Servicios;
/// <summary>
/// Acceso a datos de la tabla Reserva.
/// Los SELECT hacen JOIN con Servicio y Usuario para traer los nombres a mostrar.
/// </summary>
namespace DAL
{
    public class ReservaDAL
    {
        SqlConector connector;

        // Consulta base con los JOIN. Se le agrega el WHERE segun el caso.
        private const string SELECT_BASE =
            @"SELECT r.ID_Reserva, r.ID_Cliente, r.ID_Servicio, r.Fecha, r.Ubicacion, r.Vehiculo,
                 r.Estado, r.ID_Creador, r.ID_Editor, r.FechaCreacion,
                 s.Nombre AS NombreServicio,
                 uc.Username AS NombreCliente,
                 ucr.Username AS NombreCreador,
                 ued.Username AS NombreEditor
          FROM Reserva r
          INNER JOIN Servicio s ON s.ID_Servicio = r.ID_Servicio
          INNER JOIN Usuario uc ON uc.ID_User = r.ID_Cliente
          LEFT JOIN Usuario ucr ON ucr.ID_User = r.ID_Creador
          LEFT JOIN Usuario ued ON ued.ID_User = r.ID_Editor ";

        public ReservaDAL()
        {
            connector = new SqlConector();
        }

        public void Insertar(Reserva reserva)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"INSERT INTO Reserva (ID_Cliente, ID_Servicio, Fecha, Ubicacion, Vehiculo, Estado, FechaCreacion)
                  VALUES (@cliente, @servicio, @fecha, @ubicacion, @vehiculo, @estado, @fechaCreacion)", conn);

                cmd.Parameters.AddWithValue("@cliente", reserva.IdCliente);
                cmd.Parameters.AddWithValue("@servicio", reserva.IdServicio);
                cmd.Parameters.AddWithValue("@fecha", reserva.Fecha);
                cmd.Parameters.AddWithValue("@ubicacion", reserva.Ubicacion);
                cmd.Parameters.AddWithValue("@vehiculo", reserva.Vehiculo);
                cmd.Parameters.AddWithValue("@estado", reserva.Estado);
                cmd.Parameters.AddWithValue("@fechaCreacion", reserva.FechaCreacion);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Reserva> DevolverPorCliente(int idCliente)
        {
            List<Reserva> reservas = new List<Reserva>();

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(SELECT_BASE + " WHERE r.ID_Cliente = @cliente ORDER BY r.Fecha DESC", conn);
                cmd.Parameters.AddWithValue("@cliente", idCliente);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservas.Add(LeerReserva(reader));
                    }
                }
            }
            return reservas;
        }

        // Reservas en las que el usuario fue asignado como creador o como editor
        public List<Reserva> DevolverAsignadasA(int idUsuario)
        {
            List<Reserva> reservas = new List<Reserva>();

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(SELECT_BASE + " WHERE r.ID_Creador = @id OR r.ID_Editor = @id ORDER BY r.Fecha DESC", conn);
                cmd.Parameters.AddWithValue("@id", idUsuario);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservas.Add(LeerReserva(reader));
                    }
                }
            }
            return reservas;
        }

        public List<Reserva> DevolverTodas()
        {
            List<Reserva> reservas = new List<Reserva>();

            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(SELECT_BASE + " ORDER BY r.Fecha DESC", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservas.Add(LeerReserva(reader));
                    }
                }
            }
            return reservas;
        }

        public void ActualizarEstado(int idReserva, string estado)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Reserva SET Estado = @estado WHERE ID_Reserva = @id", conn);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@id", idReserva);
                cmd.ExecuteNonQuery();
            }
        }

        public void AsignarCreadorEditor(int idReserva, int? idCreador, int? idEditor)
        {
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Reserva SET ID_Creador = @creador, ID_Editor = @editor, Estado = @estado WHERE ID_Reserva = @id", conn);
                cmd.Parameters.AddWithValue("@creador", (object)idCreador ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@editor", (object)idEditor ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@estado", "Asignada");
                cmd.Parameters.AddWithValue("@id", idReserva);
                cmd.ExecuteNonQuery();
            }
        }

        private Reserva LeerReserva(SqlDataReader reader)
        {
            return new Reserva
            {
                Id = Convert.ToInt32(reader["ID_Reserva"]),
                IdCliente = Convert.ToInt32(reader["ID_Cliente"]),
                IdServicio = Convert.ToInt32(reader["ID_Servicio"]),
                Fecha = Convert.ToDateTime(reader["Fecha"]),
                Ubicacion = reader["Ubicacion"].ToString(),
                Vehiculo = reader["Vehiculo"].ToString(),
                Estado = reader["Estado"].ToString(),
                IdCreador = reader["ID_Creador"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ID_Creador"]),
                IdEditor = reader["ID_Editor"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ID_Editor"]),
                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                NombreServicio = reader["NombreServicio"].ToString(),
                NombreCliente = reader["NombreCliente"].ToString(),
                NombreCreador = reader["NombreCreador"] == DBNull.Value ? "" : reader["NombreCreador"].ToString(),
                NombreEditor = reader["NombreEditor"] == DBNull.Value ? "" : reader["NombreEditor"].ToString()
            };
        }
    }

}
