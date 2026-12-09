using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class TecnicoLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_Tecnicos_Consultar", Datos.P("@TecnicoID", id));
        }

        public void Crear(Tecnico u)
        {
            Datos.Ejecutar("sp_Tecnicos_Crear",
                Datos.P("@Nombre", u.Nombre),
                Datos.P("@Especialidad", u.Especialidad));
        }

        public int Modificar(Tecnico u)
        {
            return Datos.Ejecutar("sp_Tecnicos_Modificar",
                Datos.P("@TecnicoID", u.TecnicoID),
                Datos.P("@Nombre", u.Nombre),
                Datos.P("@Especialidad", u.Especialidad));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_Tecnicos_Borrar", Datos.P("@TecnicoID", id));
        }
    }
}
