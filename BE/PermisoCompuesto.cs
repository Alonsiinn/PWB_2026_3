using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de PermisoCompuesto
/// </summary>
namespace BE
{
    public class PermisoCompuesto : Permiso
    {
        public int Id { get; set; }
        public string Nombre { get; private set; }
        private List<Permiso> componentes = new List<Permiso>();
        public PermisoCompuesto(string nombre) : base(nombre)
        {
            Nombre = nombre;

        }

        public void Agregar(Permiso componente)
        {
            if (componente is PermisoCompuesto compuesto)
            {
                if (compuesto.componentes.Any(c => c.Nombre == this.Nombre))
                {
                    throw new InvalidOperationException($"El componente '{componente.Nombre}' contiene a '{this.Nombre}', por lo que habria un ciclo.");
                }
            }
            componentes.Add(componente);
        }

        public void Eliminar(Permiso componente)
        {
            componentes.Remove(componente);
        }

        public List<Permiso> ObtenerComponentes()
        {
            return componentes;
        }

        public bool TienePermiso(string permiso)
        {
            if (permiso == this.Nombre)
            {
                return true;
            }
            else
            {
                return componentes.Any(c => c.TienePermiso(permiso));
            }

        }
    }
}
