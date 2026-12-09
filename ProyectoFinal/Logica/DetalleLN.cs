using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class DetalleLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_DetallesReparacion_Consultar", Datos.P("@DetalleID", id), Datos.P("@ReparacionID", null));
        }

        public void Crear(Detalle u)
        {
            Datos.Ejecutar("sp_DetallesReparacion_Crear",
                Datos.P("@ReparacionID", u.ReparacionID),
                Datos.P("@Descripcion", u.Descripcion),
                Datos.P("@FechaInicio", u.FechaInicio),
                Datos.P("@FechaFin", u.FechaFin));
        }

        public int Modificar(Detalle u)
        {
            return Datos.Ejecutar("sp_DetallesReparacion_Modificar",
                Datos.P("@DetalleID", u.DetalleID),
                Datos.P("@ReparacionID", u.ReparacionID),
                Datos.P("@Descripcion", u.Descripcion),
                Datos.P("@FechaInicio", u.FechaInicio),
                Datos.P("@FechaFin", u.FechaFin));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_DetallesReparacion_Borrar", Datos.P("@DetalleID", id));
        }
    }
}
