<%@ Page Language="C#" AutoEventWireup="true" CodeFile="bitacora.aspx.cs" Inherits="bitacora" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="<%= ResolveUrl("~/Estilos/custom.css") %>" rel="stylesheet" />
    <title>Bitácora</title>
</head>
<body>
    <form id="frmBitacora" runat="server">
        <nav class="navbar">
             <asp:Label ID="lblUsuarioActual" runat="server" CssClass="nav-link" />

 <asp:HyperLink ID="lnkInicio" runat="server" NavigateUrl="~/Default.aspx" CssClass="nav-link">
     Inicio
 </asp:HyperLink>

 <asp:HyperLink ID="lnkLogin" runat="server" NavigateUrl="~/Login.aspx" CssClass="nav-link">
     Login
 </asp:HyperLink>

 <asp:HyperLink ID="lnkRegistro" runat="server" NavigateUrl="~/Registro.aspx" CssClass="nav-link">
 Registro
 </asp:HyperLink>

 <asp:HyperLink ID="lnkServicios" runat="server" NavigateUrl="~/servicios.aspx" CssClass="nav-link">
     Servicios
 </asp:HyperLink>

 <asp:HyperLink ID="lnkReservar" runat="server" NavigateUrl="~/reservar.aspx" CssClass="nav-link">
     Reservar
 </asp:HyperLink>

 <asp:HyperLink ID="lnkMisReservas" runat="server" NavigateUrl="~/misreservas.aspx" CssClass="nav-link">
     Mis Reservas
 </asp:HyperLink>

 <asp:HyperLink ID="lnkGestionReservas" runat="server" NavigateUrl="~/gestionreservas.aspx" CssClass="nav-link">
     Gestión de Reservas
 </asp:HyperLink>

 <asp:HyperLink ID="lnkMisAsignaciones" runat="server" NavigateUrl="~/misasignaciones.aspx" CssClass="nav-link">
     Mis Asignaciones
 </asp:HyperLink>

 <asp:HyperLink ID="lnkConfiguracion" runat="server" NavigateUrl="~/configuracion.aspx" CssClass="nav-link">
     Configuración
 </asp:HyperLink>

 <asp:HyperLink ID="lnkBitacora" runat="server" NavigateUrl="~/Bitacora.aspx" CssClass="nav-link">
     Bitácora
 </asp:HyperLink>

 

 <asp:Button 
     ID="btnCerrarSesion" 
     runat="server" 
     Text="Cerrar sesión" 
     CssClass="btn-logout" 
     OnClick="btnCerrarSesion_Click" />
        </nav>

        <main class="contenido">
            <h1>Bitácora del sistema</h1>
            <p>Registro de las acciones realizadas por los usuarios.</p>

            <asp:GridView ID="gvBitacora" runat="server" AutoGenerateColumns="false" CssClass="tabla">
                <Columns>
                    <asp:BoundField DataField="Id_bitacora" HeaderText="#" />
                    <asp:BoundField DataField="Username" HeaderText="Usuario" />
                    <asp:BoundField DataField="Accion" HeaderText="Acción" />
                    <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                </Columns>
                <EmptyDataTemplate>No hay registros en la bitácora.</EmptyDataTemplate>
            </asp:GridView>
        </main>
    </form>
</body>
</html>
