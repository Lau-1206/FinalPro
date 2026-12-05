using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal
{
    public partial class Usuarios : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarUsuarios();
            }
        }

        // consulta con el procedimiento (DBNull = todos)
        private DataTable Consultar(object id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Consultar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", id);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        private void MostrarUsuarios()
        {
            gUsuarios.DataSource = Consultar(DBNull.Value);
            gUsuarios.DataBind();
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tNombre.Text == "" || tCorreo.Text == "")
            {
                lMensaje.Text = "Ingrese el nombre y el correo.";
                return;
            }

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", tNombre.Text);
                cmd.Parameters.AddWithValue("@CorreoElectronico", tCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", tTelefono.Text);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MostrarUsuarios();
            LimpiarCampos();

            lMensaje.Text = "Usuario agregado correctamente.";
        }

        protected void gUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gUsuarios.SelectedDataKey.Value);

            DataTable dt = Consultar(codigo);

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

            DataTable dt = Consultar(codigo);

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

            int filas;

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Modificar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", Convert.ToInt32(tUsuarioID.Text));
                cmd.Parameters.AddWithValue("@Nombre", tNombre.Text);
                cmd.Parameters.AddWithValue("@CorreoElectronico", tCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", tTelefono.Text);
                cn.Open();
                filas = cmd.ExecuteNonQuery();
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
                using (SqlConnection cn = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_Usuarios_Eliminar", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioID", Convert.ToInt32(tUsuarioID.Text));
                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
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
    }
}
