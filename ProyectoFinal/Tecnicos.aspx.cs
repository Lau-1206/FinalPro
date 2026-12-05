using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoFinal
{
    public partial class Tecnicos : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarTecnicos();
            }
        }

        // consulta con el procedimiento (DBNull = todos)
        private DataTable Consultar(object id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Consultar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", id);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        private void MostrarTecnicos()
        {
            gTecnicos.DataSource = Consultar(DBNull.Value);
            gTecnicos.DataBind();
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tNombre.Text == "")
            {
                lMensaje.Text = "Ingrese el nombre del técnico.";
                return;
            }

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Insertar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", tNombre.Text);
                cmd.Parameters.AddWithValue("@Especialidad", tEspecialidad.Text);
                cn.Open();
                cmd.ExecuteNonQuery();
            }

            MostrarTecnicos();
            LimpiarCampos();

            lMensaje.Text = "Técnico agregado correctamente.";
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tTecnicoID.Text == "")
            {
                MostrarTecnicos();
                lMensaje.Text = "Se muestran todos los técnicos.";
                return;
            }

            int codigo = Convert.ToInt32(tTecnicoID.Text);

            DataTable dt = Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Técnico encontrado.";
            }
            else
            {
                lMensaje.Text = "No se encontró el técnico.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tTecnicoID.Text == "")
            {
                lMensaje.Text = "Seleccione un técnico para modificar.";
                return;
            }

            if (tNombre.Text == "")
            {
                lMensaje.Text = "Ingrese el nombre del técnico.";
                return;
            }

            int filas;

            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_Tecnicos_Modificar", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TecnicoID", Convert.ToInt32(tTecnicoID.Text));
                cmd.Parameters.AddWithValue("@Nombre", tNombre.Text);
                cmd.Parameters.AddWithValue("@Especialidad", tEspecialidad.Text);
                cn.Open();
                filas = cmd.ExecuteNonQuery();
            }

            if (filas > 0)
            {
                MostrarTecnicos();
                lMensaje.Text = "Técnico modificado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el técnico.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tTecnicoID.Text == "")
            {
                lMensaje.Text = "Seleccione un técnico para eliminar.";
                return;
            }

            int filas;

            try
            {
                using (SqlConnection cn = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_Tecnicos_Eliminar", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TecnicoID", Convert.ToInt32(tTecnicoID.Text));
                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                lMensaje.Text = "No se puede eliminar, el técnico tiene asignaciones.";
                return;
            }

            if (filas > 0)
            {
                MostrarTecnicos();
                LimpiarCampos();
                lMensaje.Text = "Técnico eliminado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el técnico.";
            }
        }

        protected void gTecnicos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gTecnicos.SelectedDataKey.Value);

            DataTable dt = Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Técnico seleccionado correctamente.";
            }
        }

        private void CargarDatos(DataRow r)
        {
            tTecnicoID.Text = r["TecnicoID"].ToString();
            tNombre.Text = r["Nombre"].ToString();
            tEspecialidad.Text = r["Especialidad"].ToString();
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void LimpiarCampos()
        {
            tTecnicoID.Text = "";
            tNombre.Text = "";
            tEspecialidad.Text = "";
        }
    }
}
