using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public partial class frmListarCategoria : Form
    {
        private DataGridView dgvCategorias;
        private Button btnNuevo, btnEditar, btnEliminar;

        public frmListarCategoria()
        {
            InicializarComponentes();
            CargarCategorias();
        }

        private void InicializarComponentes()
        {
            this.Text = "Listado de Categorías";
            this.Size = new Size(800, 500);

            dgvCategorias = new DataGridView
            {
                Dock = DockStyle.Top,
                Height = 350,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false
            };

            btnNuevo = new Button() { Text = "Nuevo", Location = new Point(20, 370) };
            btnEditar = new Button() { Text = "Editar", Location = new Point(120, 370) };
            btnEliminar = new Button() { Text = "Eliminar", Location = new Point(220, 370) };

            btnNuevo.Click += BtnNuevo_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.Add(dgvCategorias);
            Controls.Add(btnNuevo);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
        }

        private void CargarCategorias()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdCategoria, Nombre, Descripcion FROM Categorias WHERE Estado = 1", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCategorias.DataSource = dt;

                if (dgvCategorias.Columns.Contains("IdCategoria"))
                    dgvCategorias.Columns["IdCategoria"].Visible = false;
            }
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            frmCategoriaProductos f = new frmCategoriaProductos();

            if (f.ShowDialog() == DialogResult.OK)
                CargarCategorias();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
             
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmListarCategoria";
            this.Load += new System.EventHandler(this.frmListarCategoria_Load);
            this.ResumeLayout(false);

        }

        private void frmListarCategoria_Load(object sender, EventArgs e)
        {

        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría");
                return;
            }

            frmCategoriaProductos f = new frmCategoriaProductos
            {
                EsEdicion = true,
                IdCategoria = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value),
                NombreCategoria = dgvCategorias.CurrentRow.Cells["Nombre"].Value.ToString(),
                DescripcionCategoria = dgvCategorias.CurrentRow.Cells["Descripcion"].Value.ToString()
            };

            if (f.ShowDialog() == DialogResult.OK)
                CargarCategorias();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            int id = Convert.ToInt32(dgvCategorias.CurrentRow.Cells["IdCategoria"].Value);

            if (MessageBox.Show("¿Seguro que deseas eliminar esta categoría definitivamente?",
                                "Confirmar",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection cn = Conexion.Abrir())
                {
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Categorias WHERE IdCategoria = @id", cn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Categoría eliminada definitivamente");
                CargarCategorias();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "No se puede eliminar la categoría porque está siendo usada por productos.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}

