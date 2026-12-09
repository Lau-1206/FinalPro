using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Tecnicos : System.Web.UI.Page
    {
        TecnicoLN ln = new TecnicoLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarTecnicos();
            }
        }

        private void MostrarTecnicos()
        {
            gTecnicos.DataSource = ln.Consultar(null);
            gTecnicos.DataBind();
        }

        private Tecnico LeerTecnico()
        {
            Tecnico t = new Tecnico();
            t.Nombre = tNombre.Text;
            t.Especialidad = tEspecialidad.Text;
            return t;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tNombre.Text == "")
            {
                lMensaje.Text = "Ingrese el nombre del técnico.";
                return;
            }

            ln.Crear(LeerTecnico());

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

            DataTable dt = ln.Consultar(codigo);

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

            Tecnico t = LeerTecnico();
            t.TecnicoID = Convert.ToInt32(tTecnicoID.Text);

            int filas = ln.Modificar(t);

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
                filas = ln.Borrar(Convert.ToInt32(tTecnicoID.Text));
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

            DataTable dt = ln.Consultar(codigo);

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

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
