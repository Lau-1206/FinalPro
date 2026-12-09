using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Usuarios : System.Web.UI.Page
    {
        UsuarioLN ln = new UsuarioLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarUsuarios();
            }
        }

        private void MostrarUsuarios()
        {
            gUsuarios.DataSource = ln.Consultar(null);
            gUsuarios.DataBind();
        }

        private Usuario LeerUsuario()
        {
            Usuario u = new Usuario();
            u.Nombre = tNombre.Text;
            u.Correo = tCorreo.Text;
            u.Telefono = tTelefono.Text;
            return u;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tNombre.Text == "" || tCorreo.Text == "")
            {
                lMensaje.Text = "Ingrese el nombre y el correo.";
                return;
            }

            try
            {
                ln.Crear(LeerUsuario());
            }
            catch (SqlException)
            {
                lMensaje.Text = "Ese correo ya está registrado.";
                return;
            }

            MostrarUsuarios();
            LimpiarCampos();

            lMensaje.Text = "Usuario agregado correctamente.";
        }

        protected void gUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gUsuarios.SelectedDataKey.Value);

            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Usuario seleccionado correctamente.";
            }
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tUsuarioID.Text == "")
            {
                MostrarUsuarios();
                lMensaje.Text = "Se muestran todos los usuarios.";
                return;
            }

            int codigo = Convert.ToInt32(tUsuarioID.Text);

            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Usuario encontrado.";
            }
            else
            {
                lMensaje.Text = "No se encontró el usuario.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tUsuarioID.Text == "")
            {
                lMensaje.Text = "Seleccione un usuario para modificar.";
                return;
            }

            Usuario u = LeerUsuario();
            u.UsuarioID = Convert.ToInt32(tUsuarioID.Text);

            int filas;

            try
            {
                filas = ln.Modificar(u);
            }
            catch (SqlException)
            {
                lMensaje.Text = "Ese correo ya está registrado.";
                return;
            }

            if (filas > 0)
            {
                MostrarUsuarios();
                lMensaje.Text = "Usuario modificado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el usuario.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tUsuarioID.Text == "")
            {
                lMensaje.Text = "Seleccione un usuario para eliminar.";
                return;
            }

            int filas;

            try
            {
                filas = ln.Borrar(Convert.ToInt32(tUsuarioID.Text));
            }
            catch (SqlException)
            {
                lMensaje.Text = "No se puede eliminar, el usuario tiene equipos asociados.";
                return;
            }

            if (filas > 0)
            {
                MostrarUsuarios();
                LimpiarCampos();
                lMensaje.Text = "Usuario eliminado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el usuario.";
            }
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void CargarDatos(DataRow r)
        {
            tUsuarioID.Text = r["UsuarioID"].ToString();
            tNombre.Text = r["Nombre"].ToString();
            tCorreo.Text = r["CorreoElectronico"].ToString();
            tTelefono.Text = r["Telefono"].ToString();
        }

        private void LimpiarCampos()
        {
            tUsuarioID.Text = "";
            tNombre.Text = "";
            tCorreo.Text = "";
            tTelefono.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
