<%@ Page Language="C#" AutoEventWireup="true" CodeFile="servicios.aspx.cs" Inherits="servicios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Servicios</title>
</head>
<body>
    <form id="frmServicios" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="servicios.aspx">Servicios</a>
            <a class="nav-link" href="reservar.aspx">Reservar</a>
            <a class="nav-link" href="misreservas.aspx">Mis Reservas</a>
            <a class="nav-link" href="login.aspx">Login</a>
        </nav>

        <main class="contenido">
            <h1>Nuestros servicios</h1>
            <p>Elegí el pack que mejor se adapte a tu vehículo y reservá tu sesión.</p>

            <div class="cards">
                <asp:Repeater ID="rptServicios" runat="server">
                    <ItemTemplate>
                        <div class="card-servicio">
                            <h2><%# Eval("Nombre") %></h2>
                            <p class="duracion"><%# Eval("Duracion") %></p>
                            <p><%# Eval("Descripcion") %></p>
                            <p class="precio">ARS <%# string.Format("{0:N0}", Eval("Precio")) %></p>
                            <a class="btn-login" href='<%# "reservar.aspx?servicio=" + Eval("Id") %>'>Reservar</a>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </main>
    </form>
</body>
</html>
