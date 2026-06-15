using System;
using System.Drawing;
using System.Globalization;
using BE;
using BLL;

public partial class reservar : System.Web.UI.Page
{
    ServicioBLL _servicioBLL;
    ReservaBLL _reservaBLL;
    BitacoraBLL _bitacoraBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _servicioBLL = new ServicioBLL();
        _reservaBLL = new ReservaBLL();
        _bitacoraBLL = new BitacoraBLL();

        // Solo clientes logueados pueden reservar
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            CargarServicios();
        }
    }

    private void CargarServicios()
    {
        ddlServicio.DataSource = _servicioBLL.DevolverTodos();
        ddlServicio.DataBind();

        // Si vino desde la pagina de servicios con ?servicio=ID, lo dejo preseleccionado
        string idServicio = Request.QueryString["servicio"];
        if (!string.IsNullOrEmpty(idServicio) && ddlServicio.Items.FindByValue(idServicio) != null)
        {
            ddlServicio.SelectedValue = idServicio;
        }
    }

    protected void btnReservar_Click(object sender, EventArgs e)
    {
        try
        {
            // Combino fecha + hora en un solo DateTime
            DateTime fechaSesion = DateTime.ParseExact(
                txtFecha.Text + " " + txtHora.Text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            Usuario cliente = (Usuario)Session["UsuarioActual"];

            Reserva reserva = new Reserva
            {
                IdCliente = cliente.Id,
                IdServicio = Convert.ToInt32(ddlServicio.SelectedValue),
                Fecha = fechaSesion,
                Ubicacion = txtUbicacion.Text,
                Vehiculo = txtVehiculo.Text
            };

            _reservaBLL.Crear(reserva);

            _bitacoraBLL.Insertar(new Bitacora()
            {
                Id_user = cliente.Id,
                Fecha = DateTime.Now,
                Accion = "Creó una reserva"
            });

            lblMensaje.ForeColor = Color.Green;
            lblMensaje.Text = "Reserva creada correctamente. Te avisaremos cuando sea confirmada.";
        }
        catch (FormatException)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = "Completá la fecha y la hora de la sesión.";
        }
        catch (Exception ex)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = ex.Message;
        }
    }
}
