using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class ReparacionLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_Reparaciones_Consultar", Datos.P("@ReparacionID", id));
        }

        public void Crear(Reparacion u)
        {
            Datos.Ejecutar("sp_Reparaciones_Crear",
                Datos.P("@EquipoID", u.EquipoID),
                Datos.P("@FechaSolicitud", u.FechaSolicitud),
                Datos.P("@Estado", u.Estado));
        }

        public int Modificar(Reparacion u)
        {
            return Datos.Ejecutar("sp_Reparaciones_Modificar",
                Datos.P("@ReparacionID", u.ReparacionID),
                Datos.P("@EquipoID", u.EquipoID),
                Datos.P("@FechaSolicitud", u.FechaSolicitud),
                Datos.P("@Estado", u.Estado));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_Reparaciones_Borrar", Datos.P("@ReparacionID", id));
        }
    }
}
