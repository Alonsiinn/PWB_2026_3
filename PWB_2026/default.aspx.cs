using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;
using BE;

public partial class _default : System.Web.UI.Page
{
    List<Permiso> permisos;
    private PermisoBLL _permisoBLL;
    BitacoraBLL _bitacoraBLL;
    protected void Page_Load(object sender, EventArgs e)
    {
        InicializarComponentes();
        ConfigurarNavbar();
        ChequearPermisos();
        if (!IsPostBack)
        {
            if (Session["UsuarioActual"] != null)
            {
                Usuario usuario = (Usuario)Session["UsuarioActual"];
                lblMensaje.Text = "Bienvenido, " + usuario.Username + "<br/>" 
                                + "El rol del usuario es " + usuario.Rol.Nombre;
            }
            else
            {
                lblMensaje.Text = "No hay usuario logueado.";
            }
        }
    }

    private void InicializarComponentes()
    {
        _permisoBLL = new PermisoBLL();
        _bitacoraBLL = new BitacoraBLL();
    }   

    private void ChequearPermisos()
    {
        permisos = _permisoBLL.DevolverPermisos();
    }

    private void ConfigurarNavbar()
    {
        if (Session["UsuarioActual"] != null)
        {
            Usuario usuario = (Usuario)Session["UsuarioActual"];

            lnkLogin.Visible = false;
            lnkRegistro.Visible = false;
            btnCerrarSesion.Visible = true;

            lblUsuarioActual.Visible = true;
            lblUsuarioActual.Text = "Usuario: " + usuario.Username;
        }
        else
        {
            lnkLogin.Visible = true;
            lnkRegistro.Visible = true;
            btnCerrarSesion.Visible = false;

            lblUsuarioActual.Visible = false;
            lblUsuarioActual.Text = "";
        }
        MostrarOpcionesPorRol();
    }

    private void MostrarOpcionesPorRol()
    {
        if(Session["UsuarioActual"] != null)
        {
            Usuario usuario = (Usuario)Session["UsuarioActual"];
            PermisoCompuesto permisoUsuario = (PermisoCompuesto)usuario.Rol;
            lnkConfiguracion.Visible = permisoUsuario.TienePermiso("Configuracion");
            if (permisoUsuario.TienePermiso("Bitacora"))
            {
                lnkBitacora.Visible = true;
            }
            else
            {
                lnkBitacora.Visible = false;
            }
            // Reservar y Mis Reservas: para clientes con permiso Reservas
            bool puedeReservar = permisoUsuario.TienePermiso("Reservas");
            lnkReservar.Visible = puedeReservar;
            lnkMisReservas.Visible = puedeReservar;
            // Gestión de Reservas: solo para el administrador
            lnkGestionReservas.Visible = permisoUsuario.TienePermiso("GestionReservas");
            // Mis Asignaciones: para creadores y editores (permiso Entregas)
            lnkMisAsignaciones.Visible = permisoUsuario.TienePermiso("Entregas");
            if (permisoUsuario.TienePermiso("Perfil"))
            {
                // Mostrar opciones de usuario
            }
            else
            {
                // Ocultar opciones de usuario
            }
            if (permisoUsuario.TienePermiso("Productos"))
            {
                // Mostrar opciones de usuario
            }
            else
            {
                // Ocultar opciones de usuario
            }
            if (permisoUsuario.TienePermiso("Pedidos"))
            {
                // Mostrar opciones de usuario
            }
            else
            {
                // Ocultar opciones de usuario
            }
        }
        else
        {
            lnkBitacora.Visible = false;
            lnkConfiguracion.Visible = false;
            lnkReservar.Visible = false;
            lnkMisReservas.Visible = false;
            lnkGestionReservas.Visible = false;
            lnkMisAsignaciones.Visible = false;
        }
    }


    protected void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        if (Session["UsuarioActual"] != null)
        {
            
            lnkLogin.Visible = true;
            btnCerrarSesion.Visible =false;
            lblUsuarioActual.Visible=false;
            lblMensaje.Text = "No hay usuario logueado.";
            _bitacoraBLL.Insertar(new Bitacora()
            {
                Id_user = ((Usuario)Session["UsuarioActual"]).Id,
                Fecha = DateTime.Now,
                Accion = "Cierre de sesion"
            });
            Session["UsuarioActual"] = null;
            Response.Redirect("~/default.aspx");

        }
        else
        {
            
        }
    }
}