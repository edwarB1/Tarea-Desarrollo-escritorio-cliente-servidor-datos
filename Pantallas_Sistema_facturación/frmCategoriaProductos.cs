using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public partial class frmCategoriaProductos : Form
    {
        private Panel panelCard;
        private Label lblTitulo;
        private Label lblNombre;
        private Label lblDescripcion;
        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private Button btnGuardar;
        private Button btnCancelar;
        private ErrorProvider errorProvider1;

        public bool EsEdicion { get; set; } = false;
        public int IdCategoria { get; set; }

        
        public string NombreCategoria
        {
            get => txtNombre.Text;
            set => txtNombre.Text = value;
        }

        public string DescripcionCategoria
        {
            get => txtDescripcion.Text;
            set => txtDescripcion.Text = value;
        }

        public frmCategoriaProductos()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Gestión de Categorías";
            this.Size = new Size(520, 460);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(232, 241, 255);

            panelCard = new Panel()
            {
                Size = new Size(460, 380),
                Location = new Point(20, 20),
                BackColor = Color.White
            };
            panelCard.Paint += PanelCard_Paint;

            lblTitulo = new Label()
            {
                Text = "Registro de Categoría",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 95, 180),
                AutoSize = true,
                Location = new Point(110, 25)
            };

            lblNombre = new Label()
            {
                Text = "Nombre",
                Location = new Point(40, 90),
                AutoSize = true
            };

            txtNombre = new TextBox()
            {
                Name = "txtNombre",
                Location = new Point(40, 115),
                Size = new Size(360, 28)
            };
            txtNombre.TextChanged += (s, e) => errorProvider1.SetError(txtNombre, "");

            lblDescripcion = new Label()
            {
                Text = "Descripción",
                Location = new Point(40, 155),
                AutoSize = true
            };

            txtDescripcion = new TextBox()
            {
                Name = "txtDescripcion",
                Location = new Point(40, 180),
                Size = new Size(360, 80),
                Multiline = true
            };
            txtDescripcion.TextChanged += (s, e) => errorProvider1.SetError(txtDescripcion, "");

            btnGuardar = new Button()
            {
                Text = "Guardar",
                Location = new Point(90, 290),
                Size = new Size(130, 38),
                BackColor = Color.FromArgb(86, 128, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnCancelar = new Button()
            {
                Text = "Cancelar",
                Location = new Point(240, 290),
                Size = new Size(130, 38)
            };
            btnCancelar.Click += (s, e) => this.Close();

            errorProvider1 = new ErrorProvider
            {
                ContainerControl = this
            };

            panelCard.Controls.AddRange(new Control[]
            {
                lblTitulo,
                lblNombre, txtNombre,
                lblDescripcion, txtDescripcion,
                btnGuardar, btnCancelar
            });

            Controls.Add(panelCard);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(txtNombre, "Ingrese el nombre");
                txtNombre.Focus();
                return;
            }

            try
            {
                using (SqlConnection cn = Conexion.Abrir())
                {
                    SqlCommand cmd;

                    if (!EsEdicion)
                    {
                        cmd = new SqlCommand(
                            "INSERT INTO Categorias (Nombre, Descripcion, Estado) VALUES (@n, @d, 1)", cn);
                    }
                    else
                    {
                        cmd = new SqlCommand(
                            "UPDATE Categorias SET Nombre = @n, Descripcion = @d WHERE IdCategoria = @id", cn);
                        cmd.Parameters.AddWithValue("@id", IdCategoria);
                    }

                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@d", txtDescripcion.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Categoría guardada correctamente", "OK",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la categoría:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PanelCard_Paint(object sender, PaintEventArgs e)
        {
            int radius = 25;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panelCard.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panelCard.Width - radius, panelCard.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panelCard.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            panelCard.Region = new Region(path);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
             
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmCategoriaProductos";
            this.Load += new System.EventHandler(this.frmCategoriaProductos_Load);
            this.ResumeLayout(false);

        }

        private void frmCategoriaProductos_Load(object sender, EventArgs e)
        {

        }
    }
}

