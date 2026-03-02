using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmListaProductos : Form
    {
        private DataGridView dgvProductos;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Label lblTitulo;
        private Label lblBuscar;
        private TextBox txtBuscar;

        public frmListaProductos()
        {
            InicializarComponentes();
            CargarProductos();
        }

        private void InicializarComponentes()
        {
            Text = "Lista de Productos";
            Size = new Size(1100, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(232, 241, 255);

            lblTitulo = new Label
            {
                Text = "Listado de Productos",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(380, 20)
            };

            lblBuscar = new Label
            {
                Text = "Buscar:",
                Location = new Point(40, 80),
                AutoSize = true
            };

            txtBuscar = new TextBox
            {
                Location = new Point(100, 75),
                Width = 300
            };
            txtBuscar.TextChanged += TxtBuscar_TextChanged;

            dgvProductos = new DataGridView
            {
                Location = new Point(40, 120),
                Size = new Size(1000, 360),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true
            };

            btnNuevo = CrearBoton("Nuevo", new Point(350, 500));
            btnEditar = CrearBoton("Editar", new Point(500, 500));
            btnEliminar = CrearBoton("Eliminar", new Point(650, 500));

            
            btnNuevo.Click += BtnNuevo_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblBuscar, txtBuscar,
                dgvProductos, btnNuevo, btnEditar, btnEliminar
            });
        }

        private Button CrearBoton(string texto, Point location)
        {
            return new Button
            {
                Text = texto,
                Size = new Size(120, 45),
                Location = location,
                BackColor = Color.FromArgb(86, 128, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void CargarProductos(string filtro = "")
        {
            try
            {
                using (SqlConnection cn = Conexion.Abrir())
                {
                    string sql = @"
                        SELECT 
                            p.IdProducto,
                            p.Nombre,
                            c.Nombre AS Categoria,
                            p.Precio,
                            p.Stock
                        FROM Productos p
                        INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                        WHERE p.Estado = 1
                          AND (p.Nombre LIKE @filtro OR c.Nombre LIKE @filtro)
                        ORDER BY p.IdProducto DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvProductos.DataSource = dt;
                        dgvProductos.Columns["IdProducto"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos:\n" + ex.Message);
            }
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarProductos(txtBuscar.Text.Trim());
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            frmProductos f = new frmProductos();

            f.ProductoGuardado += () =>
            {
                CargarProductos();
            };

            f.ShowDialog();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells["IdProducto"].Value);
            string nombre = dgvProductos.SelectedRows[0].Cells["Nombre"].Value.ToString();
            string categoria = dgvProductos.SelectedRows[0].Cells["Categoria"].Value.ToString();
            string precio = dgvProductos.SelectedRows[0].Cells["Precio"].Value.ToString();
            string stock = dgvProductos.SelectedRows[0].Cells["Stock"].Value.ToString();

            frmProductos f = new frmProductos();
            f.CargarProducto(id, nombre, categoria, precio, stock);

            f.ProductoGuardado += () =>
            {
                CargarProductos();
            };

            f.ShowDialog();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int idProducto = Convert.ToInt32(
                dgvProductos.SelectedRows[0].Cells["IdProducto"].Value
            );

            var r = MessageBox.Show(
                "¿Desea eliminar el producto seleccionado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r != DialogResult.Yes) return;

            try
            {
                using (SqlConnection cn = Conexion.Abrir())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Productos WHERE IdProducto = @id", cn))
                {
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Producto eliminado correctamente ✔");
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar:\n" + ex.Message);
            }
        }
    }
}
