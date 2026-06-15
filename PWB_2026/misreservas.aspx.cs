using System;
using BLL;
using BE;
public partial class misreservas : System.Web.UI.Page
{
    ReservaBLL _reservaBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _reservaBLL = new ReservaBLL();

        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            Usuario cliente = (Usuario)Session["UsuarioActual"];
            gvReservas.DataSource = _reservaBLL.DevolverPorCliente(cliente.Id);
            gvReservas.DataBind();
        }
    }
}
