using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;

namespace ProyectoFinal
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnEquipos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Equipos.aspx");
        }

        protected void btnTecnicos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Tecnicos.aspx");
        }

        protected void btnUsuarios_Click(object sender, EventArgs e)
        {
            Response.Redirect("Usuarios.aspx");
        }

        protected void btnReparaciones_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reparaciones.aspx");
        }

        protected void btnDetalles_Click(object sender, EventArgs e)
        {
            Response.Redirect("DetallesReparaciones.aspx");
        }

        protected void btnAsignaciones_Click(object sender, EventArgs e)
        {
            Response.Redirect("Asignaciones.aspx");
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Response.Redirect("Login.aspx");
        }
    }
}
