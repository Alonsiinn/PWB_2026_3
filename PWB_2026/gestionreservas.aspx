<%@ Page Language="C#" AutoEventWireup="true" CodeFile="gestionreservas.aspx.cs" Inherits="gestionreservas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Gestión de Reservas</title>
</head>
<body>
    <form id="frmGestionReservas" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="servicios.aspx">Servicios</a>
            <a class="nav-link" href="gestionreservas.aspx">Gestión de Reservas</a>
        </nav>

        <main class="contenido">
            <h1>Gestión de reservas</h1>

            <asp:GridView ID="gvReservas" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:BoundField DataField="NombreCliente" HeaderText="Cliente" />
                    <asp:BoundField DataField="NombreServicio" HeaderText="Servicio" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" />
                    <asp:BoundField DataField="Vehiculo" HeaderText="Vehículo" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:BoundField DataField="NombreCreador" HeaderText="Creador" />
                    <asp:BoundField DataField="NombreEditor" HeaderText="Editor" />
                </Columns>
                <EmptyDataTemplate>No hay reservas registradas.</EmptyDataTemplate>
            </asp:GridView>

            <h2>Gestionar una reserva</h2>

            <div class="form-group">
                <asp:Label runat="server" Text="Reserva" CssClass="form-label" />
                <asp:DropDownList ID="ddlReserva" runat="server" CssClass="form-control"
                    DataValueField="Id" DataTextField="Resumen" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Estado" CssClass="form-label" />
                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-control">
                    <asp:ListItem Text="Pendiente" />
                    <asp:ListItem Text="Confirmada" />
                    <asp:ListItem Text="Completada" />
                    <asp:ListItem Text="Cancelada" />
                </asp:DropDownList>
                <asp:Button ID="btnEstado" runat="server" Text="Actualizar estado"
                    CssClass="btn-login" OnClick="btnEstado_Click" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Asignar creador" CssClass="form-label" />
                <asp:DropDownList ID="ddlCreador" runat="server" CssClass="form-control"
                    DataValueField="Id" DataTextField="Username" />
                <asp:Label runat="server" Text="Asignar editor" CssClass="form-label" />
                <asp:DropDownList ID="ddlEditor" runat="server" CssClass="form-control"
                    DataValueField="Id" DataTextField="Username" />
                <asp:Button ID="btnAsignar" runat="server" Text="Asignar equipo"
                    CssClass="btn-login" OnClick="btnAsignar_Click" />
            </div>

            <asp:Label ID="lblMensaje" runat="server" CssClass="login-error" />
        </main>
    </form>
</body>
</html>
