using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using BE;
using Servicios;
/// <summary>
/// Descripción breve de BitacoraDAL
/// </summary>
namespace DAL
{
    public class BitacoraDAL
    {
        SqlConector connector;
        SqlDataAdapter adapter;
        SqlCommandBuilder cmbd;
        DataSet ds;
        public BitacoraDAL()
        {
            connector = new SqlConector();
            adapter = new SqlDataAdapter("SELECT * FROM Bitacora", connector.ObtenerConexion());
            cmbd = new SqlCommandBuilder(adapter);
            ds = new DataSet();
            adapter.InsertCommand = cmbd.GetInsertCommand();
            adapter.UpdateCommand = cmbd.GetUpdateCommand();
            adapter.DeleteCommand = cmbd.GetDeleteCommand();

            adapter.Fill(ds, "Bitacora");
            ds.Tables["Bitacora"].PrimaryKey = new DataColumn[] { ds.Tables["Bitacora"].Columns["ID_Bitacora"] };

        }

        public void recargar()
        {
            ds.Tables["Bitacora"].Clear();
            adapter.Fill(ds, "Bitacora");
        }
        public DataSet DevolverDS()
        {
            recargar();
            return ds;
        }

        public void Insertar(Bitacora bitacora)
        {
            DataRow row = ds.Tables["Bitacora"].NewRow();
            row["ID_Bitacora"] = 0;
            row["ID_User"] = bitacora.Id_user;
            row["Accion"] = bitacora.Accion;
            row["Fecha"] = bitacora.Fecha;
            ds.Tables["Bitacora"].Rows.Add(row);
            adapter.Update(ds, "Bitacora");
        }

        // Devuelve la bitacora con el nombre del usuario (JOIN) para mostrar en la grilla
        public List<Bitacora> DevolverConUsuario()
        {
            List<Bitacora> bitacoras = new List<Bitacora>();
            using (var conn = connector.ObtenerConexion())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    @"SELECT b.ID_Bitacora, b.ID_User, b.Accion, b.Fecha, u.Username
                  FROM Bitacora b
                  INNER JOIN Usuario u ON u.ID_User = b.ID_User
                  ORDER BY b.Fecha DESC", conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        bitacoras.Add(new Bitacora
                        {
                            Id_bitacora = Convert.ToInt32(reader["ID_Bitacora"]),
                            Id_user = Convert.ToInt32(reader["ID_User"]),
                            Accion = reader["Accion"].ToString(),
                            Fecha = Convert.ToDateTime(reader["Fecha"]),
                            Username = reader["Username"].ToString()
                        });
                    }
                }
            }
            return bitacoras;
        }
    }
}
