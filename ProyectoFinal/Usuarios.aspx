<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="ProyectoFinal.Usuarios" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="Estilos.css" rel="stylesheet" />
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Mantenimiento de Usuarios</title>
</head>
<body>
    <form id="form1" runat="server">

        <div>
            <h1>Mantenimiento de Usuarios&nbsp;
                <asp:Button ID="btnVolver2" runat="server" OnClick="Button1_Click" Text="Volver inicio" />
            </h1>
            <p>Administración de los usuarios del sistema</p>

            <hr />

            <h3>Información del usuario</h3>

            <asp:Label ID="lUsuarioID" runat="server"
                Text="Código de usuario:"></asp:Label>
            <br />
            <asp:TextBox ID="tUsuarioID" runat="server"
                ReadOnly="true"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lNombre" runat="server"
                Text="Nombre completo:"></asp:Label>
            <br />
            <asp:TextBox ID="tNombre" runat="server"
                MaxLength="100"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lCorreo" runat="server"
                Text="Correo electrónico:"></asp:Label>
            <br />
            <asp:TextBox ID="tCorreo" runat="server"
                TextMode="Email" MaxLength="150"></asp:TextBox>

            <br /><br />

            <asp:Label ID="lTelefono" runat="server"
                Text="Teléfono:"></asp:Label>
            <br />
            <asp:TextBox ID="tTelefono" runat="server"
                MaxLength="20"></asp:TextBox>

            <br />

            <br /><br />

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

            <h3>Listado de usuarios</h3>

           <asp:GridView ID="gUsuarios" runat="server"
                AutoGenerateColumns="true"
                AutoGenerateSelectButton="true"
                DataKeyNames="UsuarioID"
                OnSelectedIndexChanged="gUsuarios_SelectedIndexChanged">
            </asp:GridView>
            </div>

    </form>
</body>
</html>
