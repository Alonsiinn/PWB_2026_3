using System;
using BLL;
using BE;

public partial class configuracion : System.Web.UI.Page
{
    UsuarioBLL _usuarioBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        VerificarPermisos();

        if (!IsPostBack)
        {
            _usuarioBLL = new UsuarioBLL();
            gvUsuarios.DataSource = _usuarioBLL.DevolverTodosConRol();
            gvUsuarios.DataBind();
        }
    }

    // Solo usuarios con permiso Configuracion (el rol Administrador)
    private void VerificarPermisos()
    {
        if (Session["UsuarioActual"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }
        Usuario usuario = (Usuario)Session["UsuarioActual"];
        PermisoCompuesto permisoUsuario = (PermisoCompuesto)usuario.Rol;
        if (!permisoUsuario.TienePermiso("Configuracion"))
        {
            Response.Redirect("default.aspx");
        }
    }
}
