using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmListarFacturas : Form
    {
        public static DataGridView dgvFacturas;

        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;

        public frmListarFacturas()
        {
            InicializarComponentes();
            CargarFacturasDesdeBD();
        }

        private void InicializarComponentes()
        {
            Text = "Listado de Facturas";
            ClientSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(232, 241, 255);

            dgvFacturas = new DataGridView
            {
                Location = new Point(30, 30),
                Size = new Size(840, 420),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            dgvFacturas.Columns.Add("IdFactura", "IdFactura");
            dgvFacturas.Columns["IdFactura"].Visible = false;
            dgvFacturas.Columns.Add("NumeroFactura", "N° Factura");
            dgvFacturas.Columns.Add("Cliente", "Cliente");
            dgvFacturas.Columns.Add("Empleado", "Empleado");
            dgvFacturas.Columns.Add("Fecha", "Fecha");
            dgvFacturas.Columns.Add("Total", "Total");

            btnNuevo = CrearBoton("Nuevo", new Point(220, 480));
            btnEditar = CrearBoton("Editar", new Point(380, 480));
            btnEliminar = CrearBoton("Eliminar", new Point(540, 480));

            btnNuevo.Click += (s, e) =>
            {
                new frmFacturas().ShowDialog();
                CargarFacturasDesdeBD();
            };

            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[] { dgvFacturas, btnNuevo, btnEditar, btnEliminar });
        }

        private void CargarFacturasDesdeBD()
        {
            dgvFacturas.Rows.Clear();

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT f.IdFactura, f.NumeroFactura, c.Nombre Cliente, e.Nombre Empleado,
                           f.FechaFactura, f.Total
                    FROM Facturas f
                    INNER JOIN Clientes c ON f.IdCliente = c.IdCliente
                    INNER JOIN Empleados e ON f.IdEmpleado = e.IdEmpleado
                    ORDER BY f.IdFactura DESC", cn);

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        dgvFacturas.Rows.Add(
                            dr["IdFactura"],
                            dr["NumeroFactura"].ToString(),
                            dr["Cliente"].ToString(),
                            dr["Empleado"].ToString(),
                            Convert.ToDateTime(dr["FechaFactura"]).ToShortDateString(),
                            Convert.ToDecimal(dr["Total"]).ToString("N2")
                        );
                    }
                }
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una factura");
                return;
            }

            int idFactura = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["IdFactura"].Value);

            frmFacturas frm = new frmFacturas
            {
                EsEdicion = true,
                IdFactura = idFactura
            };

            frm.CargarFacturaDesdeBD(idFactura);
            frm.ShowDialog();

            CargarFacturasDesdeBD();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una factura");
                return;
            }

            int idFactura = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["IdFactura"].Value);

            if (MessageBox.Show("¿Eliminar factura?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM DetalleFacturas WHERE IdFactura=@id; DELETE FROM Facturas WHERE IdFactura=@id", cn);
                cmd.Parameters.AddWithValue("@id", idFactura);
                cmd.ExecuteNonQuery();
            }

            CargarFacturasDesdeBD();
        }

        private Button CrearBoton(string texto, Point location)
        {
            return new Button
            {
                Text = texto,
                Size = new Size(130, 40),
                Location = location,
                BackColor = Color.FromArgb(86, 128, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }
    }
}