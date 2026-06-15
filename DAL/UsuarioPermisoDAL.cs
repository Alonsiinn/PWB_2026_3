using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Data;
using BE;
using Servicios;

namespace DAL
{
    /// <summary>
    /// Descripción breve de UsuarioPermiso
    /// </summary>
    public class UsuarioPermisoDAL
    {
        SqlConector connector;
        SqlDataAdapter adapter;
        SqlCommandBuilder cmbd;
        DataSet ds;
        public UsuarioPermisoDAL()
        {
            connector = new SqlConector();
            adapter = new SqlDataAdapter("SELECT * FROM Usuario_Permiso", connector.ObtenerConexion());
            cmbd = new SqlCommandBuilder(adapter);
            ds = new DataSet();

            adapter.InsertCommand = cmbd.GetInsertCommand();
            adapter.UpdateCommand = cmbd.GetUpdateCommand();
            adapter.DeleteCommand = cmbd.GetDeleteCommand();

            adapter.Fill(ds, "UsuarioPermisos");
        }

        public DataSet DevolverDS() { Recargar(); return ds; }

        public void Recargar()
        {
            ds.Tables["UsuarioPermisos"].Clear();
            adapter.Fill(ds, "UsuarioPermisos");
        }
    }
}