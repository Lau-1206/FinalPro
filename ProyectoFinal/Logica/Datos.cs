using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ProyectoFinal.Logica
{
    public static class Datos
    {
        static string cs = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

        public static SqlParameter P(string nombre, object valor)
        {
            return new SqlParameter(nombre, valor ?? DBNull.Value);
        }

        public static DataTable Tabla(string sp, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(sp, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(ps);
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        public static int Ejecutar(string sp, params SqlParameter[] ps)
        {
            using (SqlConnection cn = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(sp, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(ps);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
