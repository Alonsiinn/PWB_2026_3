    <%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Inicio de Sesion</title>
</head>
<body>
    <form id="frmlogin" runat="server">
        <div class="login-wrapper">

        <div class="login-card">

            <div class="login-header">
                <h1>Iniciar sesión</h1>
                <p>Ingresá tus datos para acceder al sistema</p>
            </div>

            <div class="form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Usuario" CssClass="form-label" />
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
            </div>

            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Contraseña" CssClass="form-label" />
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
            </div>

            <asp:Button 
                ID="btnEnviar" 
                runat="server" 
                Text="Loguearse" 
                CssClass="btn-login" 
                OnClick="btnEnviar_Click" />

            <asp:Label 
                ID="lblMensaje" 
                runat="server" 
                Text="" 
                CssClass="login-error" />

        </div>

    </div>
    </form>
</body>
</html>
