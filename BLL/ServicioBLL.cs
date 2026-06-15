using System.Collections.Generic;
using BE;
using DAL;
namespace BLL
{

    /// <summary>
    /// Logica de negocio de los servicios (packs).
    /// </summary>
    public class ServicioBLL
    {
        ServicioDAL _servicioDAL;

        public ServicioBLL()
        {
            _servicioDAL = new ServicioDAL();
        }

        public List<Servicio> DevolverTodos()
        {
            return _servicioDAL.DevolverTodos();
        }

        public Servicio BuscarPorId(int id)
        {
            return _servicioDAL.BuscarPorId(id);
        }
    }
}