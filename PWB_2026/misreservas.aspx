<%@ Page Language="C#" AutoEventWireup="true" CodeFile="misreservas.aspx.cs" Inherits="misreservas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Mis Reservas</title>
</head>
<body>
    <form id="frmMisReservas" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="servicios.aspx">Servicios</a>
            <a class="nav-link" href="reservar.aspx">Reservar</a>
            <a class="nav-link" href="misreservas.aspx">Mis Reservas</a>
        </nav>

        <main class="contenido">
            <h1>Mis reservas</h1>

            <asp:GridView ID="gvReservas" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:BoundField DataField="NombreServicio" HeaderText="Servicio" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" />
                    <asp:BoundField DataField="Vehiculo" HeaderText="Vehículo" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:BoundField DataField="NombreCreador" HeaderText="Creador" />
                    <asp:BoundField DataField="NombreEditor" HeaderText="Editor" />
                    <asp:HyperLinkField HeaderText="Entregas" Text="Ver entregas"
                        DataNavigateUrlFields="Id" DataNavigateUrlFormatString="entregas.aspx?reserva={0}" />
                </Columns>
                <EmptyDataTemplate>
                    Todavía no tenés reservas. <a href="servicios.aspx">Reservá tu primera sesión.</a>
                </EmptyDataTemplate>
            </asp:GridView>
        </main>
    </form>
</body>
</html>
