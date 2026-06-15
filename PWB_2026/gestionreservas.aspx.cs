using System;
using System.Drawing;
using BE;
using BLL;

public partial class gestionreservas : System.Web.UI.Page
{
    ReservaBLL _reservaBLL;
    UsuarioBLL _usuarioBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _reservaBLL = new ReservaBLL();
        _usuarioBLL = new UsuarioBLL();

        VerificarPermisos();

        if (!IsPostBack)
        {
            CargarReservas();
            CargarEquipo();
        }
    }

    // Solo usuarios con permiso GestionReservas (el rol Administrador) entran aca
    private void VerificarPermisos()
    {
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }
        Usuario usuario = (Usuario)Session["UsuarioActual"];
        PermisoCompuesto permisoUsuario = (PermisoCompuesto)usuario.Rol;
        if (!permisoUsuario.TienePermiso("GestionReservas"))
        {
            Response.Redirect("default.aspx");
        }
    }

    private void CargarReservas()
    {
        var reservas = _reservaBLL.DevolverTodas();
        gvReservas.DataSource = reservas;
        gvReservas.DataBind();

        ddlReserva.DataSource = reservas;
        ddlReserva.DataBind();
    }

    private void CargarEquipo()
    {
        ddlCreador.DataSource = _usuarioBLL.DevolverPorRol("Creador");
        ddlCreador.DataBind();

        ddlEditor.DataSource = _usuarioBLL.DevolverPorRol("Editor");
        ddlEditor.DataBind();
    }

    protected void btnEstado_Click(object sender, EventArgs e)
    {
        int idReserva = Convert.ToInt32(ddlReserva.SelectedValue);
        _reservaBLL.CambiarEstado(idReserva, ddlEstado.SelectedValue);

        Refrescar("Estado actualizado.");
    }

    protected void btnAsignar_Click(object sender, EventArgs e)
    {
        int idReserva = Convert.ToInt32(ddlReserva.SelectedValue);
        int? idCreador = string.IsNullOrEmpty(ddlCreador.SelectedValue) ? (int?)null : Convert.ToInt32(ddlCreador.SelectedValue);
        int? idEditor = string.IsNullOrEmpty(ddlEditor.SelectedValue) ? (int?)null : Convert.ToInt32(ddlEditor.SelectedValue);

        _reservaBLL.Asignar(idReserva, idCreador, idEditor);

        Refrescar("Equipo asignado. La reserva quedó en estado Asignada.");
    }

    private void Refrescar(string mensaje)
    {
        CargarReservas();
        CargarEquipo();
        lblMensaje.ForeColor = Color.Green;
        lblMensaje.Text = mensaje;
    }
}
