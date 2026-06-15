<%@ Page Language="C#" AutoEventWireup="true" CodeFile="entregas.aspx.cs" Inherits="entregas" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Entregas</title>
</head>
<body>
    <form id="frmEntregas" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="misreservas.aspx">Mis Reservas</a>
        </nav>

        <main class="contenido">
            <h1>Entregas de la reserva</h1>

            <asp:GridView ID="gvEntregas" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:HyperLinkField HeaderText="Contenido" Text="Abrir contenido"
                        DataNavigateUrlFields="Url" Target="_blank" />
                    <asp:BoundField DataField="NombreResponsable" HeaderText="Subido por" />
                    <asp:BoundField DataField="Observaciones" HeaderText="Observaciones" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                </Columns>
                <EmptyDataTemplate>Esta reserva todavía no tiene entregas.</EmptyDataTemplate>
            </asp:GridView>
        </main>
    </form>
</body>
</html>
