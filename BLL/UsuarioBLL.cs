using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using BE;
using DAL;

namespace BLL
{
    /// <summary>
    /// Descripción breve de UsuarioBLL
    /// </summary>
    public class UsuarioBLL
    {
        UsuarioAD _usuarioAD;
        UsuarioPermisoBLL _usuarioPermisoBLL;

        public UsuarioBLL()
        {
            _usuarioAD = new UsuarioAD();
            _usuarioPermisoBLL = new UsuarioPermisoBLL();
        }

        public Usuario Login(string username, string password)
        {
            Usuario usuarioActual = _usuarioAD.BuscarPorUsername(username);
            if (usuarioActual == null)
            {
                return null;
            }
            else
            {
                if (usuarioActual.Password != password)
                {
                    return null;
                }
                usuarioActual = _usuarioPermisoBLL.AsignarPermiso(usuarioActual);
                return usuarioActual;

            }
        }
        public List<Usuario> DevolverTodos()
        {
            return _usuarioAD.DevolverTodos();
        }

        public List<Usuario> DevolverPorRol(string nombreRol)
        {
            return _usuarioAD.DevolverPorRol(nombreRol);
        }

        public List<Usuario> DevolverTodosConRol()
        {
            return _usuarioAD.DevolverTodosConRol();
        }

        // Registra un usuario nuevo con el rol Cliente por defecto
        public void Registrar(string username, string password)
        {
            // Saco los espacios de los extremos antes de validar
            username = (username ?? "").Trim();
            password = password ?? "";

            // 1) No nulos ni vacíos
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Completá usuario y contraseña.");
            }

            // 2) El usuario solo puede tener letras (sin números ni símbolos).
            //    Esto evita nombres como "123" y, de paso, caracteres usados en inyección SQL.
            if (!Regex.IsMatch(username, @"^[a-zA-ZáéíóúñÁÉÍÓÚÑ]+$"))
            {
                throw new Exception("El usuario solo puede contener letras (sin números ni símbolos).");
            }

            // 3) Largos razonables
            if (username.Length < 3 || username.Length > 50)
            {
                throw new Exception("El usuario debe tener entre 3 y 50 letras.");
            }
            if (password.Length < 4)
            {
                throw new Exception("La contraseña debe tener al menos 4 caracteres.");
            }

            // 4) No repetir un usuario existente
            if (_usuarioAD.Existe(username))
            {
                throw new Exception("Ya existe un usuario con ese nombre.");
            }

            int idNuevo = _usuarioAD.Insertar(username, password);
            _usuarioAD.AsignarRolPorNombre(idNuevo, "Cliente");
        }


    }
}