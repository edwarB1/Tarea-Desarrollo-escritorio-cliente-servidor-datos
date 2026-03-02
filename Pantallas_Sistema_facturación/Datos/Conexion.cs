using System.Data.SqlClient;

namespace Pantallas_Sistema_facturación
{
    public static class Conexion
    {
        // 👇 ESTA es la cadena de conexión (no debe dar error)
        private static string cadenaConexion =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SistemaFacturacion;Integrated Security=True";

        public static SqlConnection Abrir()
        {
            SqlConnection cn = new SqlConnection(cadenaConexion);
            cn.Open();
            return cn;
        }
    }
}
