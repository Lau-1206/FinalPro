using System.Data;
using ProyectoFinal.Modelo;

namespace ProyectoFinal.Logica
{
    public class UsuarioLN
    {
        public DataTable Consultar(int? id)
        {
            return Datos.Tabla("sp_Usuarios_Consultar", Datos.P("@UsuarioID", id));
        }

        public void Crear(Usuario u)
        {
            Datos.Ejecutar("sp_Usuarios_Crear",
                Datos.P("@Nombre", u.Nombre),
                Datos.P("@Correo", u.Correo),
                Datos.P("@Telefono", u.Telefono));
        }

        public int Modificar(Usuario u)
        {
            return Datos.Ejecutar("sp_Usuarios_Modificar",
                Datos.P("@UsuarioID", u.UsuarioID),
                Datos.P("@Nombre", u.Nombre),
                Datos.P("@Correo", u.Correo),
                Datos.P("@Telefono", u.Telefono));
        }

        public int Borrar(int id)
        {
            return Datos.Ejecutar("sp_Usuarios_Borrar", Datos.P("@UsuarioID", id));
        }
    }
}
