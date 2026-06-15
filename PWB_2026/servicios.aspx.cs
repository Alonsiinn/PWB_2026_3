using System;
using BE;
using BLL;
public partial class servicios : System.Web.UI.Page
{
    ServicioBLL _servicioBLL;

    protected void Page_Load(object sender, EventArgs e)
    {
        _servicioBLL = new ServicioBLL();

        if (!IsPostBack)
        {
            rptServicios.DataSource = _servicioBLL.DevolverTodos();
            rptServicios.DataBind();
        }
    }
}
