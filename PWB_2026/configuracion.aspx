<%@ Page Language="C#" AutoEventWireup="true" CodeFile="configuracion.aspx.cs" Inherits="configuracion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Configuración</title>
</head>
<body>
    <form id="frmConfiguracion" runat="server">
        <nav class="navbar">
            <a class="nav-link" href="default.aspx">Inicio</a>
            <a class="nav-link" href="configuracion.aspx">Configuración</a>
            <a class="nav-link" href="bitacora.aspx">Bitácora</a>
        </nav>

        <main class="contenido">
            <h1>Configuración - Usuarios</h1>
            <p>Listado de usuarios registrados y su rol.</p>

            <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="#" />
                    <asp:BoundField DataField="Username" HeaderText="Usuario" />
                    <asp:BoundField DataField="RolNombre" HeaderText="Rol" />
                </Columns>
                <EmptyDataTemplate>No hay usuarios registrados.</EmptyDataTemplate>
            </asp:GridView>
        </main>
    </form>
</body>
</html>
