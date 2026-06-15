using System;
using System.Drawing;
using BE;
using BLL;
public partial class misasignaciones : System.Web.UI.Page
{
    ReservaBLL _reservaBLL;
    EntregaBLL _entregaBLL;
    BitacoraBLL _bitacoraBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _reservaBLL = new ReservaBLL();
        _entregaBLL = new EntregaBLL();
        _bitacoraBLL = new BitacoraBLL();

        VerificarPermisos();

        if (!IsPostBack)
        {
            CargarAsignaciones();
        }
    }

    // Solo usuarios con permiso Entregas (creadores y editores)
    private void VerificarPermisos()
    {
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }
        Usuario usuario = (Usuario)Session["UsuarioActual"];
        PermisoCompuesto permisoUsuario = (PermisoCompuesto)usuario.Rol;
        if (!permisoUsuario.TienePermiso("Entregas"))
        {
            Response.Redirect("default.aspx");
        }
    }

    private void CargarAsignaciones()
    {
        Usuario usuario = (Usuario)Session["UsuarioActual"];
        var reservas = _reservaBLL.DevolverAsignadasA(usuario.Id);

        gvAsignaciones.DataSource = reservas;
        gvAsignaciones.DataBind();

        ddlReserva.DataSource = reservas;
        ddlReserva.DataBind();
    }

    protected void btnSubir_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlReserva.SelectedValue == "")
            {
                throw new Exception("No tenés reservas asignadas para entregar.");
            }

            Usuario usuario = (Usuario)Session["UsuarioActual"];

            Entrega entrega = new Entrega
            {
                IdReserva = Convert.ToInt32(ddlReserva.SelectedValue),
                IdResponsable = usuario.Id,
                Url = txtUrl.Text,
                Observaciones = txtObservaciones.Text
            };

            _entregaBLL.Registrar(entrega);

            _bitacoraBLL.Insertar(new Bitacora()
            {
                Id_user = usuario.Id,
                Fecha = DateTime.Now,
                Accion = "Subió una entrega"
            });

            CargarAsignaciones();
            lblMensaje.ForeColor = Color.Green;
            lblMensaje.Text = "Entrega subida. La reserva quedó como Completada.";
        }
        catch (Exception ex)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = ex.Message;
        }
    }
}
