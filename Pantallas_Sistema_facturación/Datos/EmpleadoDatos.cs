using System.Data;
using System.Data.SqlClient;

namespace Pantallas_Sistema_facturación
{
    public static class EmpleadoDatos
    {
        public static DataTable Listar()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                string query = @"
        SELECT 
            E.IdEmpleado,
            E.Nombre,
            E.Documento,
            E.Telefono,
            ISNULL(R.NombreRol,'Sin Rol') AS Cargo
        FROM Empleados E
        LEFT JOIN RolesEmpleados R
            ON E.IdRol = R.IdRol";

                SqlDataAdapter da = new SqlDataAdapter(query, cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow ObtenerPorId(int id)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                string query = @"
        SELECT Nombre, Documento, Telefono, IdRol
        FROM Empleados
        WHERE IdEmpleado = @id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public static DataTable ListarRoles()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdRol, NombreRol FROM RolesEmpleados", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static void Guardar(int? idEmpleado, string nombre, string documento, string telefono, int idRol)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd;

                if (idEmpleado == null || idEmpleado == 0)
                {
                    cmd = new SqlCommand(@"
        INSERT INTO Empleados (Nombre, Documento, Telefono, IdRol)
        VALUES (@n, @d, @t, @rol)", cn);
                }
                else
                {
                    cmd = new SqlCommand(@"
        UPDATE Empleados SET 
            Nombre=@n,
            Documento=@d,
            Telefono=@t,
            IdRol=@rol
        WHERE IdEmpleado=@id", cn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = idEmpleado.Value;
                }

                cmd.Parameters.Add("@n", SqlDbType.VarChar).Value = nombre;
                cmd.Parameters.Add("@d", SqlDbType.VarChar).Value = documento;
                cmd.Parameters.Add("@t", SqlDbType.VarChar).Value = telefono;
                cmd.Parameters.Add("@rol", SqlDbType.Int).Value = idRol;

                cmd.ExecuteNonQuery();
            }
        }

        public static void Eliminar(int idEmpleado)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Empleados WHERE IdEmpleado=@id", cn);

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idEmpleado;
                cmd.ExecuteNonQuery();
            }
        }
    }
}

