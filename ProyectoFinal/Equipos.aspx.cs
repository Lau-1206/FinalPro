using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using ProyectoFinal.Modelo;
using ProyectoFinal.Logica;

namespace ProyectoFinal
{
    public partial class Equipos : System.Web.UI.Page
    {
        EquipoLN ln = new EquipoLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
                MostrarEquipos();
            }
        }

        private void CargarUsuarios()
        {
            dUsuarioID.DataSource = new UsuarioLN().Consultar(null);
            dUsuarioID.DataTextField = "Nombre";
            dUsuarioID.DataValueField = "UsuarioID";
            dUsuarioID.DataBind();
            dUsuarioID.Items.Insert(0, new ListItem("Seleccione un usuario", ""));
        }

        private void MostrarEquipos()
        {
            gEquipos.DataSource = ln.Consultar(null);
            gEquipos.DataBind();
        }

        private Equipo LeerEquipo()
        {
            Equipo q = new Equipo();
            q.TipoEquipo = tTipoEquipo.Text;
            q.Modelo = tModelo.Text;
            q.UsuarioID = Convert.ToInt32(dUsuarioID.SelectedValue);
            return q;
        }

        protected void bGuardar_Click(object sender, EventArgs e)
        {
            if (tTipoEquipo.Text == "" || tModelo.Text == ""
                || dUsuarioID.SelectedValue == "")
            {
                lMensaje.Text = "Complete todos los campos.";
                return;
            }

            ln.Crear(LeerEquipo());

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

            DataTable dt = ln.Consultar(codigo);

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

            Equipo q = LeerEquipo();
            q.EquipoID = Convert.ToInt32(tEquipoID.Text);

            int filas = ln.Modificar(q);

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
                filas = ln.Borrar(Convert.ToInt32(tEquipoID.Text));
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

            DataTable dt = ln.Consultar(codigo);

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

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
