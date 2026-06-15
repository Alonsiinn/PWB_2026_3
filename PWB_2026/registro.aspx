<%@ Page Language="C#" AutoEventWireup="true" CodeFile="registro.aspx.cs" Inherits="registro" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Registro</title>
</head>
<body>
    <form id="frmRegistro" runat="server">
        <div class="login-wrapper">
            <div class="login-card">
                <div class="login-header">
                    <h1>Crear cuenta</h1>
                    <p>Registrate como cliente para reservar tus sesiones</p>
                </div>

                <div class="form-group">
                    <asp:Label runat="server" Text="Usuario" CssClass="form-label" />
                    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                </div>

                <div class="form-group">
                    <asp:Label runat="server" Text="Contraseña" CssClass="form-label" />
                    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
                </div>

                <asp:Button ID="btnRegistrar" runat="server" Text="Registrarme"
                    CssClass="btn-login" OnClick="btnRegistrar_Click" />

                <asp:Label ID="lblMensaje" runat="server" CssClass="login-error" />

                <p style="margin-top:18px;">
                    <a class="nav-link" href="login.aspx">Ya tengo cuenta</a>
                </p>
            </div>
        </div>
    </form>
</body>
</html>
