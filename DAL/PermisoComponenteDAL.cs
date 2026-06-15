using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

using BE;
using Servicios;
namespace DAL
{

    /// <summary>
    /// Descripción breve de PermisoComponenteDAL
    /// </summary>
    public class PermisoComponenteDAL
    {

        private SqlConector cx;
        private SqlDataAdapter adapter;
        private SqlCommandBuilder cmbd;
        private DataSet ds;

        public PermisoComponenteDAL()
        {
            cx = new SqlConector();
            adapter = new SqlDataAdapter("SELECT * FROM Permiso_Componente", cx.ObtenerConexion());
            cmbd = new SqlCommandBuilder(adapter);
            ds = new DataSet();

            adapter.InsertCommand = cmbd.GetInsertCommand();
            adapter.UpdateCommand = cmbd.GetUpdateCommand();
            adapter.DeleteCommand = cmbd.GetDeleteCommand();

            adapter.Fill(ds, "PermisoComponentes");
        }

        public DataSet DevolverDS() { Recargar(); return ds; }

        public void GuardarCambios()
        {
            adapter.Update(ds.Tables["PermisoComponentes"]);
        }
        public void Recargar()
        {
            ds.Tables["PermisoComponentes"].Clear();
            adapter.Fill(ds, "PermisoComponentes");
        }
    }
}