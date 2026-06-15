using System;
using BLL;
using BE;

public partial class entregas : System.Web.UI.Page
{
    EntregaBLL _entregaBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            _entregaBLL = new EntregaBLL();

            int idReserva;
            if (int.TryParse(Request.QueryString["reserva"], out idReserva))
            {
                gvEntregas.DataSource = _entregaBLL.DevolverPorReserva(idReserva);
                gvEntregas.DataBind();
            }
        }
    }
}
