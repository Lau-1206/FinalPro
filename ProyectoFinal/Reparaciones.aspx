<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="ProyectoFinal.Reparaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
    <title>Mantenimiento de reparaciones</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Mantenimiento de reparaciones&nbsp;
            <asp:Button ID="btnVolver" runat="server" Text="Volver Inicio" OnClick="btnVolver_Click" />
            </h1>
            <p>Administración de reparaciones</p>
            <hr />
        </div>
        <h3>Información de reparaciones</h3>

            <asp:Label ID="lReparacionID" runat="server"
                Text="Codigo de reparacion:"></asp:Label>
            <br />
        <asp:TextBox ID="tReparacionID" runat="server" ReadOnly="True"></asp:TextBox>
        <br />
        <br />

            <asp:Label ID="lEquipoID0" runat="server"
                Text="Código del equipo:"></asp:Label>
            <br />
        <asp:DropDownList ID="dEquipoID" runat="server">
        </asp:DropDownList>
        <br />
        <br />

            <asp:Label ID="lFechaSolicitud" runat="server"
                Text="Fecha de solicitud:"></asp:Label>
            <br />
        <asp:TextBox ID="tFechaSolicitud" runat="server" Enabled="False" TextMode="Date"></asp:TextBox>
        <br />
        <br />

            <asp:Label ID="lEstado" runat="server"
                Text="Estado:"></asp:Label>
            <br />
        <asp:DropDownList ID="dEstado" runat="server">
            <asp:ListItem>Pendiente</asp:ListItem>
            <asp:ListItem>En proceso</asp:ListItem>
            <asp:ListItem>Finalizado</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        <br />
        <asp:Button ID="bGuardar" runat="server" Text="Guardar" OnClick="bGuardar_Click" />
        <asp:Button ID="bConsultar" runat="server" Text="Consultar" OnClick="bConsultar_Click" />
        <asp:Button ID="bModificar" runat="server" Text="Modificar" OnClick="bModificar_Click" />
        <asp:Button ID="bEliminar" runat="server" Text="Eliminar" OnClick="bEliminar_Click" />
        <asp:Button ID="bLimpiar" runat="server" Text="Limpiar" OnClick="bLimpiar_Click" />
&nbsp;<br />
        <asp:Label ID="lMensaje" runat="server"></asp:Label>
        <hr />
        <h3>Listado de reparaciones</h3>
        <asp:GridView ID="gReparaciones" runat="server" AutoGenerateSelectButton="True" DataKeyNames="ReparacionID">
        </asp:GridView>
    </form>
</body>
</html>
