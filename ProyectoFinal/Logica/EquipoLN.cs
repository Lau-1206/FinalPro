using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class EquipoLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_Equipos_Consultar", Datos.P("@EquipoID", id));
        }

        public void Crear(Equipo u)
        {
            Datos.Ejecutar("sp_Equipos_Crear",
                Datos.P("@TipoEquipo", u.TipoEquipo),
                Datos.P("@Modelo", u.Modelo),
                Datos.P("@UsuarioID", u.UsuarioID));
        }

        public int Modificar(Equipo u)
        {
            return Datos.Ejecutar("sp_Equipos_Modificar",
                Datos.P("@EquipoID", u.EquipoID),
                Datos.P("@TipoEquipo", u.TipoEquipo),
                Datos.P("@Modelo", u.Modelo),
                Datos.P("@UsuarioID", u.UsuarioID));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_Equipos_Borrar", Datos.P("@EquipoID", id));
        }
    }
}
