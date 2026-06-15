<%@ Page Language="C#" AutoEventWireup="true" CodeFile="misasignaciones.aspx.cs" Inherits="misasignaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Mis Asignaciones</title>
</head>
<body>
    <form id="frmMisAsignaciones" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="misasignaciones.aspx">Mis Asignaciones</a>
        </nav>

        <main class="contenido">
            <h1>Mis asignaciones</h1>
            <p>Reservas en las que fuiste asignado como creador o editor.</p>

            <asp:GridView ID="gvAsignaciones" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:BoundField DataField="NombreServicio" HeaderText="Servicio" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                    <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" />
                    <asp:BoundField DataField="Vehiculo" HeaderText="Vehículo" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                </Columns>
                <EmptyDataTemplate>Todavía no tenés reservas asignadas.</EmptyDataTemplate>
            </asp:GridView>

            <h2>Subir entrega</h2>

            <div class="form-group">
                <asp:Label runat="server" Text="Reserva" CssClass="form-label" />
                <asp:DropDownList ID="ddlReserva" runat="server" CssClass="form-control"
                    DataValueField="Id" DataTextField="Resumen" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Link del contenido" CssClass="form-label" />
                <asp:TextBox ID="txtUrl" runat="server" CssClass="form-control"
                    placeholder="https://drive.google.com/... o link a YouTube" />
            </div>

            <div class="form-group">
                <asp:Label runat="server" Text="Observaciones" CssClass="form-label" />
                <asp:TextBox ID="txtObservaciones" runat="server" CssClass="form-control"
                    TextMode="MultiLine" Rows="3" />
            </div>

            <asp:Button ID="btnSubir" runat="server" Text="Subir entrega"
                CssClass="btn-login" OnClick="btnSubir_Click" />

            <asp:Label ID="lblMensaje" runat="server" CssClass="login-error" />
        </main>
    </form>
</body>
</html>
