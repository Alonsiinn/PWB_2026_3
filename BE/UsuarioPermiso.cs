using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BE
{

    /// <summary>
    /// Descripción breve de UsuarioPermiso
    /// </summary>
    public class UsuarioPermiso
    {
        public UsuarioPermiso() { }
        public UsuarioPermiso(int IdUsuario, int IdPermiso)
        {
            IDUsuario = IdUsuario;
            IDPermiso = IdPermiso;
        }

        private int idUsuario;
        public int IDUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }
        private int idPermiso;
        public int IDPermiso
        {
            get { return idPermiso; }
            set { idPermiso = value; }
        }


    }
}