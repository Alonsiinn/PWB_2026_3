using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL;

public partial class login : System.Web.UI.Page
{
    UsuarioBLL _usuarioBLL;
    BitacoraBLL _bitacoraBLL;
    protected void Page_Load(object sender, EventArgs e)
    {
        _usuarioBLL = new UsuarioBLL();
        _bitacoraBLL = new BitacoraBLL();
        if (Session["UsuarioActual"] != null)
        {
           Response.Redirect("~/default.aspx");
        }
    }

    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            Usuario actual = _usuarioBLL.Login(username, password);
            if (actual != null)
            {
                Session["UsuarioActual"]= actual;
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Incio de sesion correcto";
                _bitacoraBLL.Insertar(new Bitacora()
                {
                    Id_user = actual.Id,
                    Fecha = DateTime.Now,
                    Accion = "Inicio de sesion"
                });
                Response.Redirect("~/default.aspx");
            }

            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = "Usuario o contrasena incorrecto";
        }
        
    }
}