using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Asignaciones : System.Web.UI.Page
    {
        AsignacionLN ln = new AsignacionLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReparaciones();
                CargarTecnicos();
                MostrarAsignaciones();
            }
        }

        private void CargarReparaciones()
        {
            dReparacionID.DataSource = new ReparacionLN().Consultar(null);
            dReparacionID.DataTextField = "ReparacionID";
            dReparacionID.DataValueField = "ReparacionID";
            dReparacionID.DataBind();
            dReparacionID.Items.Insert(0, new ListItem("Seleccione una reparación", ""));
        }

        private void CargarTecnicos()
        {
            dTecnicoID.DataSource = new TecnicoLN().Consultar(null);
            dTecnicoID.DataTextField = "Nombre";
            dTecnicoID.DataValueField = "TecnicoID";
            dTecnicoID.DataBind();
            dTecnicoID.Items.Insert(0, new ListItem("Seleccione un técnico", ""));
        }

        private void MostrarAsignaciones()
        {
            gAsignaciones.DataSource = ln.Consultar(null);
            gAsignaciones.DataBind();
        }

        private Asignacion LeerAsignacion()
        {
            Asignacion a = new Asignacion();
            a.ReparacionID = Convert.ToInt32(dReparacionID.SelectedValue);
            a.TecnicoID = Convert.ToInt32(dTecnicoID.SelectedValue);
            if (!string.IsNullOrWhiteSpace(tFechaAsignacion.Text))
            {
                a.FechaAsignacion = Convert.ToDateTime(tFechaAsignacion.Text);
            }
            return a;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (dReparacionID.SelectedValue == "" || dTecnicoID.SelectedValue == "")
            {
                lMensaje.Text = "Seleccione una reparación y un técnico.";
                return;
            }

            ln.Crear(LeerAsignacion());

            MostrarAsignaciones();
            LimpiarCampos();
            lMensaje.Text = "Asignación registrada correctamente.";
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tAsignacionID.Text == "")
            {
                MostrarAsignaciones();
                lMensaje.Text = "Se muestran todas las asignaciones.";
                return;
            }

            int codigo = Convert.ToInt32(tAsignacionID.Text);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Asignación encontrada.";
            }
            else
            {
                lMensaje.Text = "No se encontró la asignación.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tAsignacionID.Text == "")
            {
                lMensaje.Text = "Seleccione una asignación para modificar.";
                return;
            }

            if (dReparacionID.SelectedValue == "" || dTecnicoID.SelectedValue == "" || tFechaAsignacion.Text == "")
            {
                lMensaje.Text = "Complete todos los campos.";
                return;
            }

            Asignacion a = LeerAsignacion();
            a.AsignacionID = Convert.ToInt32(tAsignacionID.Text);

            int filas = ln.Modificar(a);

            if (filas > 0)
            {
                MostrarAsignaciones();
                lMensaje.Text = "Asignación modificada correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró la asignación.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tAsignacionID.Text == "")
            {
                lMensaje.Text = "Seleccione una asignación para eliminar.";
                return;
            }

            int filas = ln.Borrar(Convert.ToInt32(tAsignacionID.Text));

            if (filas > 0)
            {
                MostrarAsignaciones();
                LimpiarCampos();
                lMensaje.Text = "Asignación eliminada correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró la asignación.";
            }
        }

        protected void gAsignaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gAsignaciones.SelectedDataKey.Value);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Asignación seleccionada correctamente.";
            }
        }

        private void CargarDatos(DataRow r)
        {
            tAsignacionID.Text = r["AsignacionID"].ToString();
            dReparacionID.SelectedValue = r["ReparacionID"].ToString();
            dTecnicoID.SelectedValue = r["TecnicoID"].ToString();

            if (r["FechaAsignacion"] != DBNull.Value)
            {
                tFechaAsignacion.Text = Convert.ToDateTime(r["FechaAsignacion"]).ToString("yyyy-MM-dd");
            }
            else
            {
                tFechaAsignacion.Text = "";
            }
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void LimpiarCampos()
        {
            tAsignacionID.Text = "";
            dReparacionID.SelectedIndex = 0;
            dTecnicoID.SelectedIndex = 0;
            tFechaAsignacion.Text = "";
        }

        protected void btnVolver32_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
