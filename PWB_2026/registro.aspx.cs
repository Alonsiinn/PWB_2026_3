using System;
using System.Drawing;
using BLL;
using BE;
public partial class registro : System.Web.UI.Page
{
    UsuarioBLL _usuarioBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _usuarioBLL = new UsuarioBLL();
    }

    protected void btnRegistrar_Click(object sender, EventArgs e)
    {
        try
        {
            _usuarioBLL.Registrar(txtUsername.Text, txtPassword.Text);

            lblMensaje.ForeColor = Color.Green;
            lblMensaje.Text = "Cuenta creada. Ya podés iniciar sesión.";
        }
        catch (Exception ex)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = ex.Message;
        }
    }
}
