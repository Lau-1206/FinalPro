using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class DetallesReparacion : System.Web.UI.Page
    {
        DetalleLN ln = new DetalleLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReparaciones();
                MostrarDetalles();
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

        private void MostrarDetalles()
        {
            gDetalles.DataSource = ln.Consultar(null);
            gDetalles.DataBind();
        }

        private DateTime? Fecha(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return null;
            }
            return Convert.ToDateTime(texto);
        }

        private Detalle LeerDetalle()
        {
            Detalle d = new Detalle();
            d.ReparacionID = Convert.ToInt32(dReparacionID.SelectedValue);
            if (!string.IsNullOrWhiteSpace(tDescripcion.Text))
            {
                d.Descripcion = tDescripcion.Text;
            }
            d.FechaInicio = Fecha(tFechaInicio.Text);
            d.FechaFin = Fecha(tFechaFin.Text);
            return d;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (dReparacionID.SelectedValue == "")
            {
                lMensaje.Text = "Seleccione una reparación.";
                return;
            }

            ln.Crear(LeerDetalle());

            MostrarDetalles();
            LimpiarCampos();
            lMensaje.Text = "Detalle guardado correctamente.";
        }

        protected void bConsultar_Click(object sender, EventArgs e)
        {
            if (tDetalleID.Text == "")
            {
                MostrarDetalles();
                lMensaje.Text = "Se muestran todos los detalles.";
                return;
            }

            int codigo = Convert.ToInt32(tDetalleID.Text);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Detalle encontrado.";
            }
            else
            {
                lMensaje.Text = "No se encontró el detalle.";
            }
        }

        protected void bModificar_Click(object sender, EventArgs e)
        {
            if (tDetalleID.Text == "")
            {
                lMensaje.Text = "Seleccione un detalle para modificar.";
                return;
            }

            if (dReparacionID.SelectedValue == "")
            {
                lMensaje.Text = "Seleccione una reparación.";
                return;
            }

            Detalle d = LeerDetalle();
            d.DetalleID = Convert.ToInt32(tDetalleID.Text);

            int filas = ln.Modificar(d);

            if (filas > 0)
            {
                MostrarDetalles();
                lMensaje.Text = "Detalle modificado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el detalle.";
            }
        }

        protected void bEliminar_Click(object sender, EventArgs e)
        {
            if (tDetalleID.Text == "")
            {
                lMensaje.Text = "Seleccione un detalle para eliminar.";
                return;
            }

            int filas = ln.Borrar(Convert.ToInt32(tDetalleID.Text));

            if (filas > 0)
            {
                MostrarDetalles();
                LimpiarCampos();
                lMensaje.Text = "Detalle eliminado correctamente.";
            }
            else
            {
                lMensaje.Text = "No se encontró el detalle.";
            }
        }

        protected void gDetalles_SelectedIndexChanged(object sender, EventArgs e)
        {
            int codigo = Convert.ToInt32(gDetalles.SelectedDataKey.Value);
            DataTable dt = ln.Consultar(codigo);

            if (dt.Rows.Count > 0)
            {
                CargarDatos(dt.Rows[0]);
                lMensaje.Text = "Detalle seleccionado correctamente.";
            }
        }

        private void CargarDatos(DataRow r)
        {
            tDetalleID.Text = r["DetalleID"].ToString();
            dReparacionID.SelectedValue = r["ReparacionID"].ToString();
            tDescripcion.Text = r["Descripcion"].ToString();

            tFechaInicio.Text = r["FechaInicio"] != DBNull.Value
                ? Convert.ToDateTime(r["FechaInicio"]).ToString("yyyy-MM-dd")
                : "";

            tFechaFin.Text = r["FechaFin"] != DBNull.Value
                ? Convert.ToDateTime(r["FechaFin"]).ToString("yyyy-MM-dd")
                : "";
        }

        protected void bLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lMensaje.Text = "";
        }

        private void LimpiarCampos()
        {
            tDetalleID.Text = "";
            dReparacionID.SelectedIndex = 0;
            tDescripcion.Text = "";
            tFechaInicio.Text = "";
            tFechaFin.Text = "";
        }

        protected void btnVolver4_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
