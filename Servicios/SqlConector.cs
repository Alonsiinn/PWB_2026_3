using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Configuration;

namespace Servicios
{

    /// <summary>
    /// Descripción breve de SqlConnctor
    /// </summary>
    public class SqlConector
    {
        public SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager.ConnectionStrings["Conexion"].ToString();
            return new SqlConnection(cadena);
        }
    }
}