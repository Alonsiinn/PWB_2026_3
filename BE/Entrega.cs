using System;

/// <summary>
/// Contenido final (link + observaciones) que el creador/editor entrega para una reserva.
/// </summary>
/// 
namespace BE
{
    public class Entrega
    {
        public Entrega() { }

        public int Id { get; set; }
        public int IdReserva { get; set; }
        public int IdResponsable { get; set; }
        public string Url { get; set; }
        public string Observaciones { get; set; }
        public DateTime Fecha { get; set; }

        // Dato del JOIN, solo para mostrar
        public string NombreResponsable { get; set; }
    }
}

