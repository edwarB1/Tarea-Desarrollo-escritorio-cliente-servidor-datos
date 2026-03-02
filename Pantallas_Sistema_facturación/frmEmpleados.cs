using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmEmpleados : Form
    {
        public int IdEmpleado { get; set; } = 0;

        TextBox txtNombre, txtDocumento, txtTelefono;
        ComboBox cmbCargo;
        Button btnGuardar, btnEliminar, btnCancelar;

        public frmEmpleados()
        {
            Inicializar();
            CargarRoles();
        }

        private void Inicializar()
        {
            Text = "Empleado";
            Size = new Size(450, 400);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lbl1 = new Label() { Text = "Nombre:", Location = new Point(40, 40), AutoSize = true };
            Label lbl2 = new Label() { Text = "Documento:", Location = new Point(40, 90), AutoSize = true };
            Label lbl3 = new Label() { Text = "Teléfono:", Location = new Point(40, 140), AutoSize = true };
            Label lbl4 = new Label() { Text = "Cargo:", Location = new Point(40, 190), AutoSize = true };

            txtNombre = new TextBox() { Location = new Point(150, 35), Width = 220 };
            txtDocumento = new TextBox() { Location = new Point(150, 85), Width = 220 };
            txtTelefono = new TextBox() { Location = new Point(150, 135), Width = 220 };

            cmbCargo = new ComboBox()
            {
                Location = new Point(150, 185),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnGuardar = new Button() { Text = "Guardar", Location = new Point(50, 270), Width = 100 };
            btnEliminar = new Button() { Text = "Eliminar", Location = new Point(170, 270), Width = 100 };
            btnCancelar = new Button() { Text = "Cancelar", Location = new Point(290, 270), Width = 100 };

            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCancelar.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lbl1,lbl2,lbl3,lbl4,
                txtNombre,txtDocumento,txtTelefono,cmbCargo,
                btnGuardar,btnEliminar,btnCancelar
            });
        }

        
        private void CargarRoles()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdRol, NombreRol FROM RolesEmpleados", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCargo.DataSource = dt;
                cmbCargo.DisplayMember = "NombreRol";
                cmbCargo.ValueMember = "IdRol";
            }
        }

       
        public void CargarEmpleadoDesdeBD(int id)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                string query = @"
                    SELECT Nombre, Documento, Telefono, IdRol
                    FROM Empleados
                    WHERE IdEmpleado = @id";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        txtNombre.Text = dr["Nombre"].ToString();
                        txtDocumento.Text = dr["Documento"].ToString();
                        txtTelefono.Text = dr["Telefono"].ToString();
                        cmbCargo.SelectedValue = Convert.ToInt32(dr["IdRol"]);
                    }
                }
            }
        }

        
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Nombre y Documento son obligatorios");
                return;
            }

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd;

                if (IdEmpleado == 0)
                {
                    cmd = new SqlCommand(
                        @"INSERT INTO Empleados 
                          (Nombre, Documento, Telefono, IdRol)
                          VALUES (@n, @d, @t, @rol)", cn);
                }
                else
                {
                    cmd = new SqlCommand(
                        @"UPDATE Empleados SET 
                          Nombre=@n,
                          Documento=@d,
                          Telefono=@t,
                          IdRol=@rol
                          WHERE IdEmpleado=@id", cn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = IdEmpleado;
                }

                cmd.Parameters.Add("@n", SqlDbType.VarChar).Value = txtNombre.Text;
                cmd.Parameters.Add("@d", SqlDbType.VarChar).Value = txtDocumento.Text;
                cmd.Parameters.Add("@t", SqlDbType.VarChar).Value = txtTelefono.Text;
                cmd.Parameters.Add("@rol", SqlDbType.Int).Value = cmbCargo.SelectedValue;

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Empleado guardado correctamente ✅");
            Close();
        }

        
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (IdEmpleado == 0)
            {
                MessageBox.Show("No hay empleado seleccionado");
                return;
            }

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Empleados WHERE IdEmpleado=@id", cn);

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = IdEmpleado;

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Empleado eliminado correctamente");
                }
                catch (SqlException)
                {
                    MessageBox.Show("No se puede eliminar el empleado porque tiene registros asociados.");
                }
            }

            Close();
        }
    }
}