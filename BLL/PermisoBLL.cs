using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BE;
using DAL;

namespace BLL
{
    /// <summary>
    /// Descripción breve de PermisoBLL
    /// </summary>
    public class PermisoBLL
    {
        private readonly ORMPermisos ormPermiso;
        UsuarioBLL usuarioBLL;

        public PermisoBLL()
        {
            ormPermiso = new ORMPermisos();
        }

        public List<Permiso> DevolverPermisos()
        {
            var todos = ormPermiso.DevolverTodos();

            HashSet<int> idsHijos = new HashSet<int>();

            foreach (var compuesto in todos.OfType<PermisoCompuesto>())
            {
                foreach (var hijo in compuesto.ObtenerComponentes())
                {
                    idsHijos.Add(hijo.Id);
                }
            }

            return todos
                .Where(p => !idsHijos.Contains(p.Id))
                .ToList();
        }

        public List<Permiso> DevolverPermisosRaiz()
        {
            var todos = ormPermiso.DevolverTodos();

            HashSet<int> idsHijos = new HashSet<int>();

            foreach (var compuesto in todos.OfType<PermisoCompuesto>())
            {
                foreach (var hijo in compuesto.ObtenerComponentes())
                {
                    idsHijos.Add(hijo.Id);
                }
            }

            return todos
                .Where(p => p is PermisoCompuesto && !idsHijos.Contains(p.Id))
                .ToList();
        }

        public void CrearPermisoSimple(string nombre)
        {
            var permisoSimple = new Permiso(nombre);
            ormPermiso.Add(permisoSimple);
        }

        public void CrearPermisoCompuesto(string nombre)
        {
            var permisoCompuesto = new PermisoCompuesto(nombre);
            ormPermiso.Add(permisoCompuesto);
        }

        public void AgregarPermisoACompuesto(PermisoCompuesto padre, Permiso hijo)
        {
            if (padre.ObtenerComponentes().Any(p => p.Id == hijo.Id)) return;


            padre.Agregar(hijo);
            ormPermiso.AgregarRelacion(padre.Id, hijo.Id);
            ormPermiso.Update(padre);
        }
        private bool GenerariaCiclo(Permiso padre, Permiso posibleHijo)
        {
            if (padre == null || posibleHijo == null)
                return false;

            if (padre == posibleHijo)
                return true;

            if (padre is PermisoCompuesto compuesto)
            {
                foreach (var hijo in compuesto.ObtenerComponentes())
                {
                    if (GenerariaCiclo(hijo, posibleHijo))
                        return true;
                }
            }
            return false;
        }

        public void QuitarPermisoDeCompuesto(PermisoCompuesto compuesto, Permiso permiso)
        {
            compuesto.Eliminar(permiso);
            ormPermiso.EliminarRelacion(compuesto.Id, permiso.Id);
            ormPermiso.Update(compuesto);
        }

        /* public void EliminarPermiso(Permiso permiso)
         {
             var usuarios = usuarioBLL.DevolverTodos();
             foreach (var usuario in usuarios)
             {
                 if (usuario.ObtenerPermisos().Find(P => P.TienePermiso(permiso.Nombre)) != null)
                 {
                      return;
                 }
             }
             if (permiso is PermisoCompuesto compuesto)
             {

                 foreach (var hijo in compuesto.ObtenerComponentes())
                 {
                     ormPermiso.EliminarRelacion(compuesto.Id, hijo.Id);

                 }
             }

             ormPermiso.Delete(permiso);
         }*/
    }
}