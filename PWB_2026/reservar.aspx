<%@ Page Language="C#" AutoEventWireup="true" CodeFile="reservar.aspx.cs" Inherits="reservar" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Reservar sesión</title>
</head>
<body>
    <form id="frmReservar" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="servicios.aspx">Servicios</a>
            <a class="nav-link" href="reservar.aspx">Reservar</a>
            <a class="nav-link" href="misreservas.aspx">Mis Reservas</a>
        </nav>

        <main class="contenido">
            <h1>Reservar una sesión</h1>

            <div class="form-group">
                <asp:Label runat="server" Text="Servicio" CssClass="form-label" />
                <asp:DropDownList ID="ddlServicio" runat="server" CssClass="form-control"
                    DataValueField="Id" DataTextField="Nombre" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Fecha" CssClass="form-label" />
                <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="form-control" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Hora" CssClass="form-label" />
                <asp:TextBox ID="txtHora" runat="server" TextMode="Time" CssClass="form-control" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Ubicación" CssClass="form-label" />
                <asp:TextBox ID="txtUbicacion" runat="server" CssClass="form-control" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Datos del vehículo" CssClass="form-label" />
                <asp:TextBox ID="txtVehiculo" runat="server" CssClass="form-control"
                    placeholder="Marca, modelo, año" />
            </div>

            <asp:Button ID="btnReservar" runat="server" Text="Confirmar reserva"
                CssClass="btn-login" OnClick="btnReservar_Click" />

            <asp:Label ID="lblMensaje" runat="server" CssClass="login-error" />
        </main>
    </form>
</body>
</html>
