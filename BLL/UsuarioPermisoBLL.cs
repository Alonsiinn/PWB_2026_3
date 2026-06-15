using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace BLL
{

    /// <summary>
    /// Descripción breve de UsuarioPermisoBLL
    /// </summary>
    public class UsuarioPermisoBLL
    {
        UsuarioPermisoDAL _usuarioPermisoDAL;
        List<UsuarioPermiso> _usuarioPermisos;
        PermisoBLL _permisoBLL;
        public UsuarioPermisoBLL()
        {
            _usuarioPermisoDAL = new UsuarioPermisoDAL();
            _usuarioPermisos = new List<UsuarioPermiso>();
            _permisoBLL = new PermisoBLL();
            DataSet ds = _usuarioPermisoDAL.DevolverDS();
            foreach (DataRow row in ds.Tables["UsuarioPermisos"].Rows)
            {
                _usuarioPermisos.Add(new UsuarioPermiso
                {
                    IDUsuario = Convert.ToInt32(row["ID_User"]),
                    IDPermiso = Convert.ToInt32(row["ID_Permiso"])
                });
            }
        }
        public Usuario AsignarPermiso(Usuario conectado)
        {
            int idPermiso = _usuarioPermisos.Where(up => up.IDUsuario == conectado.Id).Select(up => up.IDPermiso).FirstOrDefault();
            Permiso Rol_Usuario = _permisoBLL.DevolverPermisos().Where(x => x.Id == idPermiso).First();
            conectado.Rol = Rol_Usuario;
            return conectado;
        }
    }
}