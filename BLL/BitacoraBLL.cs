using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using BE;
using DAL;
/// <summary>
/// Descripción breve de BitacoraBLL
/// </summary>
namespace BLL
{
    public class BitacoraBLL
    {
        private BitacoraDAL bitacoraDAL;
        DataSet ds;
        public BitacoraBLL()
        {
            bitacoraDAL = new BitacoraDAL();
            ds = new DataSet();
            ds = bitacoraDAL.DevolverDS();
        }
        public void Insertar(Bitacora bitacora)
        {
            bitacoraDAL.Insertar(bitacora);
        }
        public List<Bitacora> DevolverConUsuario()
        {
            return bitacoraDAL.DevolverConUsuario();
        }

        public List<Bitacora> DevolverBitacoras()
        {
            List<Bitacora> bitacoras = new List<Bitacora>();
            foreach (DataRow row in ds.Tables["Bitacora"].Rows)
            {
                bitacoras.Add(new Bitacora
                {
                    Id_bitacora = Convert.ToInt32(row["ID_Bitacora"]),
                    Id_user = Convert.ToInt32(row["ID_User"]),
                    Accion = row["Accion"].ToString(),
                    Fecha = Convert.ToDateTime(row["Fecha"])
                });
            }
            return bitacoras;
        }
    }
}
