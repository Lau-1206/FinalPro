<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DetallesReparaciones.aspx.cs" Inherits="ProyectoFinal.DetallesReparacion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
    <title>Detalles de reparaciones</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Detalles de reparaciones&nbsp;
                <asp:Button ID="btnVolver4" runat="server" Text="Volver Inicio" OnClick="btnVolver4_Click" />
            </h1>
            <p>Administrar los detalles de reparaciones</p>
            <hr />
            <h3>Detalles</h3>
                <asp:Label ID="lDetalleID" runat="server" Text="Codigo de detalle:"></asp:Label>
                <br />
                <asp:TextBox ID="tDetalleID" runat="server" ReadOnly="True"></asp:TextBox>
                <br />
            <br />
                <asp:Label ID="LReparacionID" runat="server" Text="Codigo de reparacion:"></asp:Label>
                <br />
                <asp:DropDownList ID="dReparacionID" runat="server">
                </asp:DropDownList>
                <br />
            <br />
                <asp:Label ID="lDescripcion" runat="server" Text="Descripcion:"></asp:Label>
                <br />
                <asp:TextBox ID="tDescripcion" runat="server" MaxLength="200"></asp:TextBox>
                <br />
            <br />
                <asp:Label ID="lFechaInicio" runat="server" Text="Fecha de inicio:"></asp:Label>
                <br />
                <asp:TextBox ID="tFechaInicio" runat="server" TextMode="Date"></asp:TextBox>
                <br />
            <br />
                <asp:Label ID="lFechaFin" runat="server" Text="Fecha de finalizacion:"></asp:Label>
                <br />
                <asp:TextBox ID="tFechaFin" runat="server" TextMode="Date"></asp:TextBox>
            <br />
            <br />
            <br />
            <asp:Button ID="bGuardar" runat="server" Text="Guardar" OnClick="bGuardar_Click" />
            <asp:Button ID="bConsultar" runat="server" Text="Consultar" OnClick="bConsultar_Click" />
            <asp:Button ID="bModificar" runat="server" Text="Modificar" OnClick="bModificar_Click" />
            <asp:Button ID="bEliminar" runat="server" OnClick="bEliminar_Click" Text="Eliminar" />
            <asp:Button ID="bLimpiar" runat="server" Text="Limpiar" OnClick="bLimpiar_Click" />
            <br />
            <asp:Label ID="lMensaje" runat="server"></asp:Label>
            <br />
            <hr />
            <h3>Listado de detalles</h3>
            <p>
                <asp:GridView ID="gDetalles" runat="server" AutoGenerateSelectButton="True" DataKeyNames="DetalleID">
                </asp:GridView>
            </p>
        </div>
    </form>
</body>
</html>
