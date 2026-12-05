
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tecnicos.aspx.cs" Inherits="ProyectoFinal.Tecnicos" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Mantenimiento de Técnicos</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Mantenimiento de Técnicos</h2>

        <p>
            ID del técnico:
            <asp:TextBox ID="tTecnicoID" runat="server" ReadOnly="true"></asp:TextBox>
        </p>

        <p>
            Nombre:
            <asp:TextBox ID="tNombre" runat="server" MaxLength="100"></asp:TextBox>
        </p>

        <p>
            Especialidad:
            <asp:TextBox ID="tEspecialidad" runat="server" MaxLength="100"></asp:TextBox>
        </p>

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

        <br /><br />

        <asp:GridView ID="gTecnicos" runat="server"
            AutoGenerateColumns="true"
            AutoGenerateSelectButton="true"
            DataKeyNames="TecnicoID"
            OnSelectedIndexChanged="gTecnicos_SelectedIndexChanged">
        </asp:GridView>

    </form>
</body>
</html>
