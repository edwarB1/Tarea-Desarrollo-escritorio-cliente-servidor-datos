using System;
using System.Data.SqlClient;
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

                SqlCommand cmd = new SqlCommand(query, cn);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        dgvEmpleados.Rows.Add(
                            dr["IdEmpleado"].ToString(),
                            dr["Nombre"].ToString(),
                            dr["Documento"].ToString(),
                            dr["Telefono"].ToString(),
                            dr["Cargo"].ToString()
                        );
                    }
                }
                try
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dgvEmpleados.Rows.Add(
                                dr["IdEmpleado"],
                                dr["Nombre"],
                                dr["Documento"],
                                dr["Telefono"],
                                dr["Cargo"]
                            );
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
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

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Empleados WHERE IdEmpleado=@id", cn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            CargarEmpleadosDesdeBD();
        }
    }
}

