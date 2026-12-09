<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ProyectoFinal.Inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Inicio</title>
</head>
<body>
    <h1>Bienvenido al Sistema de Administración</h1>
    <p>Seleccione una opción para continuar:</p>
    <form id="form1" runat="server">
        <hr />
        <asp:Button ID="btnUsuarios" runat="server" Height="50px" Text="Usuarios" Width="100px" OnClick="btnUsuarios_Click" />
        <div><br /></div>
        <asp:Button ID="btnEquipos" runat="server" Height="50px" Text="Equipos" Width="100px" OnClick="btnEquipos_Click" />
        <div><br /></div>
        <asp:Button ID="btnTecnicos" runat="server" Height="50px" Text="Tecnicos" Width="100px" OnClick="btnTecnicos_Click" />
        <br />
        <br />
        <asp:Button ID="btnReparaciones" runat="server" Height="50px" Text="Reparaciones" Width="100px" OnClick="btnReparaciones_Click" />
        <br />
        <br />
        <asp:Button ID="btnDetalles" runat="server" Height="50px" Text="Detalles" Width="100px" OnClick="btnDetalles_Click" />
        <br />
        <br />
        <asp:Button ID="btnAsignaciones" runat="server" Height="50px" Text="Asignaciones" Width="100px" OnClick="btnAsignaciones_Click" />
        <br />
        <br />
        <asp:Button ID="btnSalir" runat="server" Height="50px" Text="Cerrar sesión" Width="120px" OnClick="btnSalir_Click" />
        <hr />
    </form>
</body>
</html>
