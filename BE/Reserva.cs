using System;

/// <summary>
/// Representa la reserva de una sesion de fotografia/video que hace un cliente.
/// </summary>
namespace BE
{
    public class Reserva
    {
        public Reserva() { }

        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdServicio { get; set; }
        public DateTime Fecha { get; set; }          // fecha y hora de la sesion
        public string Ubicacion { get; set; }
        public string Vehiculo { get; set; }
        public string Estado { get; set; }           // Pendiente, Confirmada, Asignada, Completada, Cancelada
        public int? IdCreador { get; set; }
        public int? IdEditor { get; set; }
        public DateTime FechaCreacion { get; set; }

        // Datos que vienen de los JOIN, solo para mostrar en pantalla
        public string NombreServicio { get; set; }
        public string NombreCliente { get; set; }
        public string NombreCreador { get; set; }
        public string NombreEditor { get; set; }

        // Texto corto para mostrar la reserva en un combo
        public string Resumen
        {
            get { return "#" + Id + " - " + NombreCliente + " - " + NombreServicio; }
        }
    }

}
