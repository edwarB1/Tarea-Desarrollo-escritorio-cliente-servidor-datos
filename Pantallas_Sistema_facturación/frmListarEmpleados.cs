using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmListarEmpleados : Form
    {
        public static DataGridView dgvEmpleados;
        Button btnNuevo, btnEditar, btnEliminar;

        public frmListarEmpleados()
        {
            Inicializar();
            CargarEmpleadosDesdeBD();
        }

        private void Inicializar()
        {
            Text = "Empleados";
            Size = new Size(900, 600);

            dgvEmpleados = new DataGridView()
            {
                Location = new Point(30, 30),
                Size = new Size(820, 400),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            dgvEmpleados.Columns.Add("IdEmpleado", "Id");
            dgvEmpleados.Columns["IdEmpleado"].Visible = false;
            dgvEmpleados.Columns.Add("Nombre", "Nombre");
            dgvEmpleados.Columns.Add("Documento", "Documento");
            dgvEmpleados.Columns.Add("Telefono", "Teléfono");
            dgvEmpleados.Columns.Add("Cargo", "Cargo");

            btnNuevo = new Button() { Text = "Nuevo", Location = new Point(200, 460) };
            btnEditar = new Button() { Text = "Editar", Location = new Point(350, 460) };
            btnEliminar = new Button() { Text = "Eliminar", Location = new Point(500, 460) };

            btnNuevo.Click += (s, e) =>
            {
                new frmEmpleados().ShowDialog();
                CargarEmpleadosDesdeBD();
            };

            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[] { dgvEmpleados, btnNuevo, btnEditar, btnEliminar });
        }

        private void CargarEmpleadosDesdeBD()
        {
            dgvEmpleados.Rows.Clear();
            DataTable dt = EmpleadoDatos.Listar();

            foreach (DataRow row in dt.Rows)
            {
                dgvEmpleados.Rows.Add(
                    row["IdEmpleado"],
                    row["Nombre"],
                    row["Documento"],
                    row["Telefono"],
                    row["Cargo"]
                );
            }
        }
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un empleado");
                return;
            }

            int id = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);

            frmEmpleados frm = new frmEmpleados();
            frm.IdEmpleado = id;
            frm.CargarEmpleadoDesdeBD(id);
            frm.ShowDialog();

            CargarEmpleadosDesdeBD();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null)
                return;

            int id = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["IdEmpleado"].Value);

            EmpleadoDatos.Eliminar(id);

            CargarEmpleadosDesdeBD();
        }
    }
}

