<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ProyectoFinal.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link href="Estilos.css" rel="stylesheet" />
    <title>Iniciar sesión</title>
</head>
<body>
    <form id="form1" runat="server" class="login">
        <h1>Iniciar sesión</h1>
        <p>Sistema de reparaciones de equipos</p>
        <hr />

        <asp:Label ID="lUsuario" runat="server" Text="Usuario:"></asp:Label>
        <br />
        <asp:TextBox ID="tUsuario" runat="server" MaxLength="50"></asp:TextBox>

        <br /><br />

        <asp:Label ID="lClave" runat="server" Text="Contraseña:"></asp:Label>
        <br />
        <asp:TextBox ID="tClave" runat="server" TextMode="Password" MaxLength="100"></asp:TextBox>

        <br /><br />

        <asp:Button ID="bIngresar" runat="server" Text="Ingresar" OnClick="bIngresar_Click" />

        <br /><br />

        <asp:Label ID="lMensaje" runat="server"></asp:Label>
    </form>
</body>
</html>
