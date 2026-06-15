
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using BE;

namespace DAL
{
    public class ORMPermisos
    {

        private PermisoDAL permisoDAL = new PermisoDAL();
        private PermisoComponenteDAL componenteDAL = new PermisoComponenteDAL();

        private DataTable dtPermisos;
        private DataTable dtComponentes;

        public ORMPermisos()
        {
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];
        }

        public void Add(Permiso permiso)
        {
            if (permiso.Id != 0) return;

            int nuevoID = permisoDAL.InsertarPermisoSP(permiso.Nombre, permiso is PermisoCompuesto);
            permiso.Id = nuevoID;

            if (permiso is PermisoCompuesto compuesto)
            {
                foreach (var hijo in compuesto.ObtenerComponentes())
                {
                    Add(hijo); // Recursivo

                    DataRow rel = dtComponentes.NewRow();
                    rel["ID_Padre"] = permiso.Id;
                    rel["ID_Hijo"] = hijo.Id;
                    dtComponentes.Rows.Add(rel);
                }

                componenteDAL.GuardarCambios();
            }
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];

        }

        public Permiso GetByID(int id)
        {
            return DevolverTodos()
                .FirstOrDefault(p => p.Id == id);
        }

        private void CargarHijos(PermisoCompuesto padre)
        {
            foreach (DataRow row in dtComponentes.Select($"ID_Padre = {padre.Id}"))
            {
                int idHijo = Convert.ToInt32(row["ID_Hijo"]);
                var hijo = GetByID(idHijo);
                if (hijo != null)
                    padre.Agregar(hijo);
            }
        }

        public List<Permiso> DevolverTodos()
        {
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];

            Dictionary<int, Permiso> permisos = new Dictionary<int, Permiso>();

            foreach (DataRow row in dtPermisos.Rows)
            {
                int id = Convert.ToInt32(row["ID_Permiso"]);
                string nombre = row["Nombre"].ToString();
                bool esCompuesto = Convert.ToBoolean(row["EsCompuesto"]);

                Permiso permiso = esCompuesto
                    ? new PermisoCompuesto(nombre)
                    : new Permiso(nombre);

                permiso.Id = id;

                permisos.Add(id, permiso);
            }

            foreach (DataRow row in dtComponentes.Rows)
            {
                int idPadre = Convert.ToInt32(row["ID_Padre"]);
                int idHijo = Convert.ToInt32(row["ID_Hijo"]);

                if (permisos.ContainsKey(idPadre) && permisos.ContainsKey(idHijo))
                {
                    Permiso padre = permisos[idPadre];
                    Permiso hijo = permisos[idHijo];

                    if (padre is PermisoCompuesto compuesto)
                    {
                        compuesto.Agregar(hijo);
                    }
                }
            }

            return permisos.Values.ToList();
        }

        public void Update(Permiso entity)
        {
            var row = dtPermisos.Rows.Find(entity.Id);
            if (row != null)
            {
                row["Nombre"] = entity.Nombre;
                row["EsCompuesto"] = entity is PermisoCompuesto ? 1 : 0;
                permisoDAL.GuardarCambios();
            }
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];
        }

        public void Delete(Permiso entity)
        {
            var row = dtPermisos.Rows.Find(entity.Id);
            if (row != null)
            {

                foreach (DataRow dr in dtComponentes.Select($"ID_Padre = {entity.Id} OR ID_Hijo = {entity.Id}"))
                    dr.Delete();

                componenteDAL.GuardarCambios();


                row.Delete();
                permisoDAL.GuardarCambios();
            }
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];
        }

        public bool Existe(string username)
        {
            throw new NotImplementedException();
        }

        public int RecuperarUltimo()
        {
            if (dtPermisos.Rows.Count == 0) return 0;
            return Convert.ToInt32(dtPermisos.Rows[dtPermisos.Rows.Count - 1]["ID_Permiso"]);
        }
        public void AgregarRelacion(int idPadre, int idHijo)
        {
            DataRow rel = dtComponentes.NewRow();
            rel["ID_Padre"] = idPadre;
            rel["ID_Hijo"] = idHijo;
            dtComponentes.Rows.Add(rel);
            componenteDAL.GuardarCambios();
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];
        }

        public void EliminarRelacion(int idPadre, int idHijo)
        {
            foreach (DataRow row in dtComponentes.Select($"ID_Padre = {idPadre} AND ID_Hijo = {idHijo}"))
            {
                row.Delete();
            }
            componenteDAL.GuardarCambios();
            dtPermisos = permisoDAL.DevolverDS().Tables["Permisos"];
            dtComponentes = componenteDAL.DevolverDS().Tables["PermisoComponentes"];
        }
    }
}