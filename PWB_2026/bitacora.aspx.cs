using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;
using BE;

public partial class bitacora : System.Web.UI.Page
{
    BitacoraBLL _bitacoraBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        VerificarPermisos();

        if (!IsPostBack)
        {
            _bitacoraBLL = new BitacoraBLL();
            gvBitacora.DataSource = _bitacoraBLL.DevolverConUsuario();
            gvBitacora.DataBind();
        }
    }

    private void VerificarPermisos()
    {
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }
        Usuario usuario = (Usuario)Session["UsuarioActual"];
        PermisoCompuesto permisoUsuario = (PermisoCompuesto)usuario.Rol;
        if (!permisoUsuario.TienePermiso("Bitacora"))
        {
            Response.Redirect("default.aspx");
            return;
        }
    }
    protected void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        if (Session["UsuarioActual"] != null)
        {

            lnkLogin.Visible = true;
            btnCerrarSesion.Visible = false;
            lblUsuarioActual.Visible = false;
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