using System.Data;

namespace ProyectoFinal.Logica
{
    public class LoginLN
    {
        public DataTable Validar(string usuario, string clave)
        {
            return Datos.Tabla("sp_Login_Validar",
                Datos.P("@NombreUsuario", usuario),
                Datos.P("@Clave", clave));
        }
    }
}
