using System;
using System.Data;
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
            DataTable dt = EmpleadoDatos.ListarRoles();
            cmbCargo.DataSource = dt;
            cmbCargo.DisplayMember = "NombreRol";
            cmbCargo.ValueMember = "IdRol";
        }

       
        public void CargarEmpleadoDesdeBD(int id)
        {
            DataRow row = EmpleadoDatos.ObtenerPorId(id);
            if (row == null) return;

            txtNombre.Text = row["Nombre"].ToString();
            txtDocumento.Text = row["Documento"].ToString();
            txtTelefono.Text = row["Telefono"].ToString();
            cmbCargo.SelectedValue = Convert.ToInt32(row["IdRol"]);
        }

        
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("Nombre y Documento son obligatorios");
                return;
            }

            EmpleadoDatos.Guardar(
                IdEmpleado == 0 ? (int?)null : IdEmpleado,
                txtNombre.Text,
                txtDocumento.Text,
                txtTelefono.Text,
                Convert.ToInt32(cmbCargo.SelectedValue)
            );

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

            try
            {
                EmpleadoDatos.Eliminar(IdEmpleado);
                MessageBox.Show("Empleado eliminado correctamente");
            }
            catch (Exception)
            {
                MessageBox.Show("No se puede eliminar el empleado porque tiene registros asociados.");
            }

            Close();
        }
    }
}