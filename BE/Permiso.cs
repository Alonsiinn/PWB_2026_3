using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Descripción breve de Permiso
/// </summary>
namespace BE
{
    public class Permiso
    {
        public int Id;
        public string Nombre;
        public Permiso(string nombre)
        {
            Nombre = nombre;
        }
        public void Agregar(Permiso componente)
        {
            throw new NotImplementedException("No se pueden agregar componentes a un permiso simple.");
        }

        public void Eliminar(Permiso componente)
        {
            throw new NotImplementedException("No se pueden eliminar componentes de un permiso simple.");
        }

        public List<Permiso> ObtenerComponentes()
        {
            return new List<Permiso> { this };
        }

        public bool TienePermiso(string permiso)
        {
            return Nombre == permiso;
        }
    }
}
