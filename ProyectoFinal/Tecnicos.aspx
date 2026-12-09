
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tecnicos.aspx.cs" Inherits="ProyectoFinal.Tecnicos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
    <title>Mantenimiento de Técnicos</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Mantenimiento de Técnicos&nbsp;
            <asp:Button ID="btnVolver1" runat="server" OnClick="Button1_Click" Text="Volver inicio" />
        </h1>
        <p>Administración de los técnicos</p>

        <hr />

        <h3>Información de los técnicos</h3>

            <asp:Label ID="Lidtecnico" runat="server" Text="ID del técnico:"></asp:Label>

            <br />

            <asp:TextBox ID="tTecnicoID" runat="server" ReadOnly="true"></asp:TextBox>

            <br />
        <br />

            <asp:Label ID="Lnombre" runat="server" Text="Nombre:"></asp:Label>

            <br />

            <asp:TextBox ID="tNombre" runat="server" MaxLength="100"></asp:TextBox>

            <br />
        <br />

            <asp:Label ID="Lespecialidad" runat="server" Text="Especialidad:"></asp:Label>

            <br />

            <asp:TextBox ID="tEspecialidad" runat="server" MaxLength="100"></asp:TextBox>
        <br />

        <p>
            <asp:Button ID="bGuardar" runat="server" Text="Guardar"
                OnClick="bGuardar_Click" />

            <asp:Button ID="bConsultar" runat="server" Text="Consultar"
                OnClick="bConsultar_Click" />

            <asp:Button ID="bModificar" runat="server" Text="Modificar"
                OnClick="bModificar_Click" />

            <asp:Button ID="bEliminar" runat="server" Text="Eliminar"
                OnClick="bEliminar_Click" />

            <asp:Button ID="bLimpiar" runat="server" Text="Limpiar"
                OnClick="bLimpiar_Click" />
        </p>

        <asp:Label ID="lMensaje" runat="server"></asp:Label>

        <hr />

        <h3>Listado de técnicos</h3>

        <asp:GridView ID="gTecnicos" runat="server"
            AutoGenerateColumns="true"
            AutoGenerateSelectButton="true"
            DataKeyNames="TecnicoID"
            OnSelectedIndexChanged="gTecnicos_SelectedIndexChanged">
        </asp:GridView>

    </form>
</body>
</html>
