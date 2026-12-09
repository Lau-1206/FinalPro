<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Asignaciones.aspx.cs" Inherits="ProyectoFinal.Asignaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
    <title>Mantenimiento de Asignaciones</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Mantenimiento de Asignaciones&nbsp;
                <asp:Button ID="btnVolver32" runat="server" Text="Volver Inicio" OnClick="btnVolver32_Click" />
            </h1>
            <p>Administración de Asignaciones</p>
            <hr />
            <h3>Información de Asignaciones</h3>
                <asp:Label ID="lAsignacionID" runat="server" Text="ID de asignación:"></asp:Label>
                <br />
                <asp:TextBox ID="tAsignacionID" runat="server" ReadOnly="True"></asp:TextBox>
                <br />
            <br />
                <asp:Label ID="lReparacionID" runat="server" Text="ID de reparacion:"></asp:Label>
                <br />
                <asp:DropDownList ID="dReparacionID" runat="server">
                </asp:DropDownList>
                <br />
            <br />
                <asp:Label ID="lTecnicoID" runat="server" Text="ID del tecnico:"></asp:Label>
                <br />
                <asp:DropDownList ID="dTecnicoID" runat="server">
                </asp:DropDownList>
                <br />
            <br />
                <asp:Label ID="lFechaAsignacion" runat="server" Text="Fecha de asignacion:"></asp:Label>
                <br />
                <asp:TextBox ID="tFechaAsignacion" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <br />
            <br />
            <asp:Button ID="bGuardar" runat="server" Text="Guardar" OnClick="bGuardar_Click" />
            <asp:Button ID="bConsultar" runat="server" Text="Consultar" OnClick="bConsultar_Click" />
            <asp:Button ID="bModificar" runat="server" Text="Modificar" OnClick="bModificar_Click" />
            <asp:Button ID="bEliminar" runat="server" Text="Eliminar" OnClick="bEliminar_Click" />
            <asp:Button ID="bLimpiar" runat="server" Text="Limpiar" OnClick="bLimpiar_Click" />
            <br />
            <asp:Label ID="lMensaje" runat="server"></asp:Label>
            <hr />
            <h3>Listado de Asignaciones</h3>
            <p>
                <asp:GridView ID="gAsignaciones" runat="server" AutoGenerateSelectButton="True" DataKeyNames="AsignacionID">
                </asp:GridView>
            </p>
        </div>
    </form>
</body>
</html>
