using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace BE 
{
    public class Usuario
    {
        public Usuario(int id, string username, string password)
        {
            Username = username;
            Password = password;
            Id = id;
        }

        private int _id;
        private string _username;
        private string _password;
        private Permiso _rol;


        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public Permiso Rol
        {
            get { return _rol; }
            set { _rol = value; }
        }

        // Nombre del rol como texto, para poder mostrarlo en grillas (Eval lee propiedades, no campos)
        public string RolNombre
        {
            get { return _rol != null ? _rol.Nombre : ""; }
        }
    }
}

