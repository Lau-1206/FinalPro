using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        ReparacionLN ln = new ReparacionLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEquipos();
                MostrarReparaciones();
            }
        }

        private void CargarEquipos()
        {
            dEquipoID.DataSource = new EquipoLN().Consultar(null);
            dEquipoID.DataTextField = "Modelo";
            dEquipoID.DataValueField = "EquipoID";
            dEquipoID.DataBind();
            dEquipoID.Items.Insert(0, new ListItem("Seleccione un equipo", ""));
        }

        private void MostrarReparaciones()
        {
            gReparaciones.DataSource = ln.Consultar(null);
            gReparaciones.DataBind();
        }

        private DateTime? Fecha(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }
            return Convert.ToDateTime(texto);
        }

        private Reparacion LeerReparacion()
        {
            Reparacion r = new Reparacion();
            r.EquipoID = Convert.ToInt32(dEquipoID.SelectedValue);
            r.FechaSolicitud = Fecha(tFechaSolicitud.Text);
            r.Estado = dEstado.SelectedValue;
            return r;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (dEquipoID.SelectedValue == "")
            {
                lMensaje.Text = "Seleccione un equipo.";
                return;
            }

            ln.Crear(LeerReparacion());

            MostrarReparaciones();
            LimpiarCampos();
            lMensaje.Text = "Reparación registrada correctamente.";
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tReparacionID.Text == "")
            {
                MostrarReparaciones();
                lMensaje.Text = "Se muestran todas las reparaciones.";
                return;
            }

            int codigo = Convert.ToInt32(tReparacionID.Text);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Reparación encontrada.";
            }
            else
            {
                lMensaje.Text = "No se encontró la reparación.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tReparacionID.Text == "")
            {
                lMensaje.Text = "Seleccione una reparación para modificar.";
                return;
            }

            if (dEquipoID.SelectedValue == "" || tFechaSolicitud.Text == "")
            {
                lMensaje.Text = "Complete el equipo y la fecha de solicitud.";
                return;
            }

            Reparacion r = LeerReparacion();
            r.ReparacionID = Convert.ToInt32(tReparacionID.Text);

            int filas = ln.Modificar(r);

            if (filas > 0)
            {
                MostrarReparaciones();
                lMensaje.Text = "Reparación modificada correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró la reparación.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tReparacionID.Text == "")
            {
                lMensaje.Text = "Seleccione una reparación para eliminar.";
                return;
            }

            int filas;

            try
            {
                filas = ln.Borrar(Convert.ToInt32(tReparacionID.Text));
            }
            catch (SqlException)
            {
                lMensaje.Text = "No se puede eliminar, la reparación tiene asignaciones o detalles.";
                return;
            }

            if (filas > 0)
            {
                MostrarReparaciones();
                LimpiarCampos();
                lMensaje.Text = "Reparación eliminada correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró la reparación.";
            }
        }

        protected void gReparaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gReparaciones.SelectedDataKey.Value);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Reparación seleccionada correctamente.";
            }
        }

        private void CargarDatos(DataRow r)
        {
            tReparacionID.Text = r["ReparacionID"].ToString();
            dEquipoID.SelectedValue = r["EquipoID"].ToString();

            if (r["FechaSolicitud"] != DBNull.Value)
            {
                tFechaSolicitud.Text = Convert.ToDateTime(r["FechaSolicitud"]).ToString("yyyy-MM-dd");
            }
            else
            {
                tFechaSolicitud.Text = "";
            }

            string estado = r["Estado"].ToString();
            if (dEstado.Items.FindByValue(estado) != null)
            {
                dEstado.SelectedValue = estado;
            }
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void LimpiarCampos()
        {
            tReparacionID.Text = "";
            dEquipoID.SelectedIndex = 0;
            tFechaSolicitud.Text = "";
            dEstado.SelectedIndex = 0;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
