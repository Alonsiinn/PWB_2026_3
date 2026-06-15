using System;

/// <summary>
/// Representa un pack/servicio que ofrece AFLOS Films (Rolling, Pro, Elite).
/// </summary>
namespace BE
{
    public class Servicio
    {
        public Servicio() { }

        public Servicio(int id, string nombre, string descripcion, string duracion, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Duracion = duracion;
            Precio = precio;
        }

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Duracion { get; set; }
        public decimal Precio { get; set; }
    }

}
