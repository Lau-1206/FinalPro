
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="ProyectoFinal.Equipos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Mantenimiento de Equipos</title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <h1>Mantenimiento de Equipos&nbsp;
                <asp:Button ID="btnVolver1" runat="server" OnClick="Button1_Click" Text="Volver inicio" />
            </h1>
            <p>Administración de los equipos registrados</p>

            <hr />

            <h3>Información del equipo</h3>

            <asp:Label ID="lEquipoID" runat="server"
                Text="Código del equipo:"></asp:Label>
            <br />
            <asp:TextBox ID="tEquipoID" runat="server"
                ReadOnly="true"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lTipoEquipo" runat="server"
                Text="Tipo de equipo:"></asp:Label>
            <br />
            <asp:TextBox ID="tTipoEquipo" runat="server"
                MaxLength="80"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lModelo" runat="server"
                Text="Modelo:"></asp:Label>
            <br />
            <asp:TextBox ID="tModelo" runat="server"
                MaxLength="80"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lUsuarioID" runat="server"
                Text="Usuario propietario:"></asp:Label>
            <br />
            <asp:DropDownList ID="dUsuarioID" runat="server">
            </asp:DropDownList>

            <br />
            <br />
            <br />

            <asp:Button ID="bGuardar" runat="server"
                Text="Guardar" OnClick="bGuardar_Click" />

            <asp:Button ID="bConsultar" runat="server"
                Text="Consultar" OnClick="bConsultar_Click" />

            <asp:Button ID="bModificar" runat="server"
                Text="Modificar" OnClick="bModificar_Click" />

            <asp:Button ID="bEliminar" runat="server"
                Text="Eliminar" OnClick="bEliminar_Click" />

            <asp:Button ID="bLimpiar" runat="server"
                Text="Limpiar" OnClick="bLimpiar_Click" />

            <br /><br />

            <asp:Label ID="lMensaje" runat="server"></asp:Label>

            <hr />

            <h3>Listado de equipos</h3>

            <asp:GridView ID="gEquipos" runat="server"
                AutoGenerateColumns="true"
                AutoGenerateSelectButton="true"
                DataKeyNames="EquipoID"
                OnSelectedIndexChanged="gEquipos_SelectedIndexChanged">
            </asp:GridView>

        </div>

    </form>
</body>
</html>
