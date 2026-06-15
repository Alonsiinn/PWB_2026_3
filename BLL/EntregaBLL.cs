using System;
using System.Collections.Generic;
using BE;
using DAL;
namespace BLL
{

    /// <summary>
    /// Logica de negocio de las entregas de contenido.
    /// </summary>
    public class EntregaBLL
    {
        EntregaDAL _entregaDAL;
        ReservaBLL _reservaBLL;

        public EntregaBLL()
        {
            _entregaDAL = new EntregaDAL();
            _reservaBLL = new ReservaBLL();
        }

        // Registra la entrega y deja la reserva como Completada
        public void Registrar(Entrega entrega)
        {
            if (string.IsNullOrWhiteSpace(entrega.Url))
            {
                throw new Exception("Tenés que indicar el link del contenido entregado.");
            }

            entrega.Fecha = DateTime.Now;
            _entregaDAL.Insertar(entrega);
            _reservaBLL.CambiarEstado(entrega.IdReserva, "Completada");
        }

        public List<Entrega> DevolverPorReserva(int idReserva)
        {
            return _entregaDAL.DevolverPorReserva(idReserva);
        }
    }
}