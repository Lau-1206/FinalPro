using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class AsignacionLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_Asignaciones_Consultar", Datos.P("@AsignacionID", id));
        }

        public void Crear(Asignacion u)
        {
            Datos.Ejecutar("sp_Asignaciones_Crear",
                Datos.P("@ReparacionID", u.ReparacionID),
                Datos.P("@TecnicoID", u.TecnicoID),
                Datos.P("@FechaAsignacion", u.FechaAsignacion));
        }

        public int Modificar(Asignacion u)
        {
            return Datos.Ejecutar("sp_Asignaciones_Modificar",
                Datos.P("@AsignacionID", u.AsignacionID),
                Datos.P("@ReparacionID", u.ReparacionID),
                Datos.P("@TecnicoID", u.TecnicoID),
                Datos.P("@FechaAsignacion", u.FechaAsignacion));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_Asignaciones_Borrar", Datos.P("@AsignacionID", id));
        }
    }
}
