using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Bitacora
/// </summary>
namespace BE
{
    public class Bitacora
    {
        public Bitacora()
        {
            //
            // TODO: Agregar aquí la lógica del constructor
            //
        }
        private int id_bitacora;
        private int id_user;
        private string accion;
        private DateTime fecha;

        public int Id_bitacora
        {
            get { return id_bitacora; }
            set { id_bitacora = value; }
        }

        public int Id_user
        {
            get { return id_user; }
            set { id_user = value; }
        }

        public string Accion
        {
            get { return accion; }
            set { accion = value; }
        }

        public DateTime Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }

        // Nombre del usuario (viene del JOIN), solo para mostrar en la grilla
        public string Username { get; set; }
    }
}
