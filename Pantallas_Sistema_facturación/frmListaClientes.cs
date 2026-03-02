using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Pantallas_Sistema_facturación
{
    /// <summary>
    /// Formulario para listar y administrar clientes.
    /// </summary>
    public class frmListaClientes : Form
    {
        #region Controles

        private DataGridView dgvClientes;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private TextBox txtBuscar;

        #endregion

        #region Colores

        private readonly Color azulFondo = Color.FromArgb(240, 246, 255);
        private readonly Color azulPrincipal = Color.FromArgb(86, 128, 233);
        private readonly Color azulHover = Color.FromArgb(120, 160, 255);

        #endregion

        #region Constructor

        public frmListaClientes()
        {
            InicializarComponentes();
            CargarClientes(); 
        }

        #endregion

        #region Inicialización

        private void InicializarComponentes()
        {
            Text = "Lista de Clientes";
            Size = new Size(950, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = azulFondo;
            Font = new Font("Segoe UI", 10);

            Label lblTitulo = new Label
            {
                Text = "Lista de Clientes",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = azulPrincipal,
                AutoSize = true,
                Location = new Point(350, 10)
            };

            Label lblBuscar = new Label
            {
                Text = "Buscar:",
                Location = new Point(20, 50),
                AutoSize = true
            };

            txtBuscar = new TextBox
            {
                Location = new Point(90, 45),
                Width = 300
            };
            txtBuscar.TextChanged += TxtBuscar_TextChanged;

            dgvClientes = CrearGrid();

            btnNuevo = CrearBoton("Nuevo", 200);
            btnEditar = CrearBoton("Editar", 400);
            btnEliminar = CrearBoton("Eliminar", 600);

            btnNuevo.Click += BtnNuevo_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            Controls.AddRange(new Control[]
            {
                lblTitulo,
                lblBuscar,
                txtBuscar,
                dgvClientes,
                btnNuevo,
                btnEditar,
                btnEliminar
            });
        }

        #endregion

        #region Grid

        private DataGridView CrearGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Location = new Point(20, 80),
                Size = new Size(900, 320),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = azulPrincipal;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(230, 238, 255);

            return dgv;
        }

        #endregion

        #region Datos BD

        private void CargarClientes()
        {
            try
            {
                using (SqlConnection cn = Conexion.Abrir())
                {
                    string sql = @"SELECT 
                                       IdCliente,
                                       Nombre,
                                       Documento,
                                       Direccion,
                                       Telefono,
                                       Correo
                                   FROM Clientes
                                   WHERE Estado = 1";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvClientes.DataSource = dt;
                        dgvClientes.Columns["IdCliente"].Visible = false; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Búsqueda

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvClientes.DataSource == null) return;

            DataTable dt = (DataTable)dgvClientes.DataSource;
            string texto = txtBuscar.Text.Trim().Replace("'", "''");

            dt.DefaultView.RowFilter =
                $"Nombre LIKE '%{texto}%' OR Documento LIKE '%{texto}%'";
        }

        #endregion

        #region Botones

        private Button CrearBoton(string texto, int x)
        {
            Button btn = new Button
            {
                Text = texto,
                Location = new Point(x, 420),
                Size = new Size(130, 45),
                BackColor = azulPrincipal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = azulHover;
            btn.MouseLeave += (s, e) => btn.BackColor = azulPrincipal;

            return btn;
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            frmClientes frm = new frmClientes();
            frm.FormClosed += (s, ev) => CargarClientes();
            frm.ShowDialog();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (!HayFilaSeleccionada())
                return;

            DataGridViewRow fila = dgvClientes.SelectedRows[0];

            int id = Convert.ToInt32(fila.Cells["IdCliente"].Value);

            frmClientes frm = new frmClientes(
                id,
                fila.Cells["Nombre"].Value.ToString(),
                fila.Cells["Documento"].Value.ToString(),
                fila.Cells["Direccion"].Value.ToString(),
                fila.Cells["Telefono"].Value.ToString(),
                fila.Cells["Correo"].Value.ToString()
            );

            frm.FormClosed += (s, ev) => CargarClientes();
            frm.ShowDialog();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!HayFilaSeleccionada())
                return;

            DialogResult r = MessageBox.Show(
                "¿Eliminar definitivamente este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["IdCliente"].Value);

                using (SqlConnection cn = Conexion.Abrir())
                {
                    string sql = "DELETE FROM Clientes WHERE IdCliente = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarClientes();
                MessageBox.Show("Cliente eliminado de la base de datos ✔");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar:\n" + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }


        #endregion

        #region Utilidades

        private bool HayFilaSeleccionada()
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Seleccione un cliente.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmListaClientes";
            this.Load += new System.EventHandler(this.frmListaClientes_Load);
            this.ResumeLayout(false);

        }

        private void frmListaClientes_Load(object sender, EventArgs e)
        {

        }
    }
}


