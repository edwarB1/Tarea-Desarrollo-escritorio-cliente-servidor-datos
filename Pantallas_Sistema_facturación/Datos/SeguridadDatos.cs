using System.Data;
using System.Data.SqlClient;

namespace Pantallas_Sistema_facturación
{
    public static class SeguridadDatos
    {
        public static bool ValidarLogin(string usuario, string clave, out string nombreEmpleado)
        {
            nombreEmpleado = string.Empty;

            using (SqlConnection cn = Conexion.Abrir())
            {
                string sql = @"
        SELECT U.IdUsuario, E.Nombre
        FROM Usuarios U
        INNER JOIN Empleados E 
            ON U.IdEmpleado = E.IdEmpleado
        WHERE U.Usuario = @u
          AND U.Clave = @c
          AND U.Estado = 1";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar).Value = usuario;
                    cmd.Parameters.Add("@c", SqlDbType.NVarChar).Value = clave;

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            nombreEmpleado = dr["Nombre"].ToString();
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public static DataTable ListarEmpleados()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdEmpleado, Nombre FROM Empleados ORDER BY Nombre", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable ListarUsuarios()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                string sql = @"
        SELECT 
            U.IdUsuario,
            E.Nombre AS Empleado,
            U.Usuario,
            CASE WHEN U.Estado = 1 THEN 'Activo' ELSE 'Inactivo' END AS Estado
        FROM Usuarios U
        INNER JOIN Empleados E ON U.IdEmpleado = E.IdEmpleado";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow ObtenerUsuarioPorId(int idUsuario)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                string sql = @"
        SELECT IdUsuario, IdEmpleado, Usuario, Clave, Estado
        FROM Usuarios
        WHERE IdUsuario = @id";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public static void GuardarUsuario(int? idUsuario, int idEmpleado, string usuario, string clave, bool activo)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd;

                if (idUsuario == null || idUsuario == 0)
                {
                    cmd = new SqlCommand(@"
        INSERT INTO Usuarios (IdEmpleado, Usuario, Clave, Estado)
        VALUES (@idEmp, @usu, @cla, @est)", cn);
                }
                else
                {
                    cmd = new SqlCommand(@"
        UPDATE Usuarios
        SET IdEmpleado = @idEmp,
            Usuario   = @usu,
            Clave     = @cla,
            Estado    = @est
        WHERE IdUsuario = @id", cn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario.Value;
                }

                cmd.Parameters.Add("@idEmp", SqlDbType.Int).Value = idEmpleado;
                cmd.Parameters.Add("@usu", SqlDbType.NVarChar).Value = usuario;
                cmd.Parameters.Add("@cla", SqlDbType.NVarChar).Value = clave;
                cmd.Parameters.Add("@est", SqlDbType.Int).Value = activo ? 1 : 0;

                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarUsuario(int idUsuario)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Usuarios WHERE IdUsuario = @id", cn);

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuario;
                cmd.ExecuteNonQuery();
            }
        }
    }
}

