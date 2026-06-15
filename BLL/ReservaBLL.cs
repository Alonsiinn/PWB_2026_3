using System;
using System.Collections.Generic;
using BE;
using DAL;
namespace BLL
{

    /// <summary>
    /// Logica de negocio de las reservas.
    /// </summary>
    public class ReservaBLL
    {
        ReservaDAL _reservaDAL;

        public ReservaBLL()
        {
            _reservaDAL = new ReservaDAL();
        }

        // Crea una reserva nueva. Valida que la fecha sea futura y deja el estado en Pendiente.
        public void Crear(Reserva reserva)
        {
            // Campos obligatorios: no pueden quedar vacíos
            if (string.IsNullOrWhiteSpace(reserva.Ubicacion))
            {
                throw new Exception("Indicá la ubicación de la sesión.");
            }
            if (string.IsNullOrWhiteSpace(reserva.Vehiculo))
            {
                throw new Exception("Indicá los datos del vehículo.");
            }
            if (reserva.Fecha <= DateTime.Now)
            {
                throw new Exception("La fecha de la sesion debe ser posterior a hoy.");
            }

            reserva.Estado = "Pendiente";
            reserva.FechaCreacion = DateTime.Now;
            _reservaDAL.Insertar(reserva);
        }

        public List<Reserva> DevolverPorCliente(int idCliente)
        {
            return _reservaDAL.DevolverPorCliente(idCliente);
        }

        public List<Reserva> DevolverTodas()
        {
            return _reservaDAL.DevolverTodas();
        }

        public List<Reserva> DevolverAsignadasA(int idUsuario)
        {
            return _reservaDAL.DevolverAsignadasA(idUsuario);
        }

        public void CambiarEstado(int idReserva, string estado)
        {
            _reservaDAL.ActualizarEstado(idReserva, estado);
        }

        public void Asignar(int idReserva, int? idCreador, int? idEditor)
        {
            _reservaDAL.AsignarCreadorEditor(idReserva, idCreador, idEditor);
        }
    }
}