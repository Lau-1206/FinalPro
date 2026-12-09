using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Security;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void bIngresar_Click(object sender, EventArgs e)
        {
            if (tUsuario.Text == "" || tClave.Text == "")
            {
                lMensaje.Text = "Ingrese el usuario y la contraseña.";
                return;
            }

            DataTable dt;

            try
            {
                dt = new LoginLN().Validar(tUsuario.Text.Trim(), tClave.Text);
            }
            catch (SqlException)
            {
                lMensaje.Text = "No se pudo conectar con la base de datos.";
                return;
            }

            if (dt.Rows.Count > 0)
            {
                FormsAuthentication.RedirectFromLoginPage(tUsuario.Text.Trim(), false);
            }
            else
            {
                lMensaje.Text = "Usuario o contraseña incorrectos.";
            }
        }
    }
}
