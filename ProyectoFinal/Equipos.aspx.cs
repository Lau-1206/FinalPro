using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal
{
    public partial class Equipos : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
                MostrarEquipos();
            }
        }

        // llena la lista desplegable con sp_Usuarios_Consultar
        private void CargarUsuarios()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Usuarios_Consultar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioID", DBNull.Value);
                new SqlDataAdapter(cmd).Fill(dt);
            }

            dUsuarioID.DataSource = dt;
            dUsuarioID.DataTextField = "Nombre";
            dUsuarioID.DataValueField = "UsuarioID";
            dUsuarioID.DataBind();
            dUsuarioID.Items.Insert(0, new ListItem("Seleccione un usuario", ""));
        }

        // consulta con el procedimiento (DBNull = todos)
        private DataTable Consultar(object id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Equipos_Consultar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", id);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        private void MostrarEquipos()
        {
            gEquipos.DataSource = Consultar(DBNull.Value);
            gEquipos.DataBind();
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tTipoEquipo.Text == "" || tModelo.Text == ""
                || dUsuarioID.SelectedValue == "")
            {
                lMensaje.Text = "Complete todos los campos.";
                return;
            }

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Equipos_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TipoEquipo", tTipoEquipo.Text);
                cmd.Parameters.AddWithValue("@Modelo", tModelo.Text);
                cmd.Parameters.AddWithValue("@UsuarioID", Convert.ToInt32(dUsuarioID.SelectedValue));
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MostrarEquipos();
            LimpiarCampos();

            lMensaje.Text = "Equipo agregado correctamente.";
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tEquipoID.Text == "")
            {
                MostrarEquipos();
                lMensaje.Text = "Se muestran todos los equipos.";
                return;
            }

            int codigo = Convert.ToInt32(tEquipoID.Text);

            DataTable dt = Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Equipo encontrado.";
            }
            else
            {
                lMensaje.Text = "No se encontró el equipo.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tEquipoID.Text == "")
            {
                lMensaje.Text = "Seleccione un equipo para modificar.";
                return;
            }

            if (dUsuarioID.SelectedValue == "")
            {
                lMensaje.Text = "Seleccione un usuario.";
                return;
            }

            int filas;

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Equipos_Modificar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EquipoID", Convert.ToInt32(tEquipoID.Text));
                cmd.Parameters.AddWithValue("@TipoEquipo", tTipoEquipo.Text);
                cmd.Parameters.AddWithValue("@Modelo", tModelo.Text);
                cmd.Parameters.AddWithValue("@UsuarioID", Convert.ToInt32(dUsuarioID.SelectedValue));
                cn.Open();
                filas = cmd.ExecuteNonQuery();
            }

            if (filas > 0)
            {
                MostrarEquipos();
                lMensaje.Text = "Equipo modificado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el equipo.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tEquipoID.Text == "")
            {
                lMensaje.Text = "Seleccione un equipo para eliminar.";
                return;
            }

            int filas;

            try
            {
                using (SqlConnection cn = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_Equipos_Eliminar", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EquipoID", Convert.ToInt32(tEquipoID.Text));
                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                lMensaje.Text = "No se puede eliminar, el equipo tiene reparaciones.";
                return;
            }

            if (filas > 0)
            {
                MostrarEquipos();
                LimpiarCampos();
                lMensaje.Text = "Equipo eliminado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el equipo.";
            }
        }

        protected void gEquipos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gEquipos.SelectedDataKey.Value);

            DataTable dt = Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Equipo seleccionado correctamente.";
            }
        }

        private void CargarDatos(DataRow r)
        {
            tEquipoID.Text = r["EquipoID"].ToString();
            tTipoEquipo.Text = r["TipoEquipo"].ToString();
            tModelo.Text = r["Modelo"].ToString();
            dUsuarioID.SelectedValue = r["UsuarioID"].ToString();
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void LimpiarCampos()
        {
            tEquipoID.Text = "";
            tTipoEquipo.Text = "";
            tModelo.Text = "";
            dUsuarioID.SelectedIndex = 0;
        }
    }
}
