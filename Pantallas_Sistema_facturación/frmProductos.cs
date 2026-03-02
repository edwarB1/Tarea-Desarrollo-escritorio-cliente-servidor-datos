using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmProductos : Form
    {
        public event Action ProductoGuardado;

        private TextBox txtNombre, txtPrecio, txtStock;
        private ComboBox cmbCategoria;
        private Button btnGuardar, btnCancelar;

        private bool modoEdicion = false;
        private int idProducto = 0;

        public frmProductos()
        {
            InicializarComponentes();
            CargarCategorias();
        }

        private void InicializarComponentes()
        {
            Text = "Producto";
            Size = new Size(400, 350);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblNombre = new Label { Text = "Nombre", Location = new Point(30, 30) };
            txtNombre = new TextBox { Location = new Point(30, 55), Width = 300 };

            Label lblCategoria = new Label { Text = "Categoría", Location = new Point(30, 90) };
            cmbCategoria = new ComboBox
            {
                Location = new Point(30, 115),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblPrecio = new Label { Text = "Precio", Location = new Point(30, 150) };
            txtPrecio = new TextBox { Location = new Point(30, 175), Width = 300 };

            Label lblStock = new Label { Text = "Stock", Location = new Point(30, 210) };
            txtStock = new TextBox { Location = new Point(30, 235), Width = 300 };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(80, 280), Width = 100 };
            btnCancelar = new Button { Text = "Cancelar", Location = new Point(200, 280), Width = 100 };

            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                lblNombre, txtNombre,
                lblCategoria, cmbCategoria,
                lblPrecio, txtPrecio,
                lblStock, txtStock,
                btnGuardar, btnCancelar
            });
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "frmProductos";
            this.Load += new System.EventHandler(this.frmProductos_Load);
            this.ResumeLayout(false);

        }

        private void frmProductos_Load(object sender, EventArgs e)
        {

        }

        private void CargarCategorias()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdCategoria, Nombre FROM Categorias WHERE Estado = 1", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCategoria.DataSource = dt;
                cmbCategoria.DisplayMember = "Nombre";
                cmbCategoria.ValueMember = "IdCategoria";
            }
        }

        public void CargarProducto(int id, string nombre, string categoria, string precio, string stock)
        {
            modoEdicion = true;
            idProducto = id;

            txtNombre.Text = nombre;
            txtPrecio.Text = precio;
            txtStock.Text = stock;

            cmbCategoria.Text = categoria; 
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del producto.");
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                !decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtStock.Text) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Ingrese un stock válido.");
                txtStock.Focus();
                return;
            }

            if (cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una categoría.");
                return;
            }

            
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd;

                if (!modoEdicion)
                {
                    cmd = new SqlCommand(
                        @"INSERT INTO Productos 
                  (Nombre, Precio, Stock, IdCategoria, Estado)
                  VALUES (@n, @p, @s, @c, 1)", cn);
                }
                else
                {
                    cmd = new SqlCommand(
                        @"UPDATE Productos
                  SET Nombre=@n, Precio=@p, Stock=@s, IdCategoria=@c
                  WHERE IdProducto=@id", cn);

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = idProducto;
                }

                cmd.Parameters.Add("@n", SqlDbType.NVarChar).Value = txtNombre.Text.Trim();
                cmd.Parameters.Add("@p", SqlDbType.Decimal).Value = precio;
                cmd.Parameters.Add("@s", SqlDbType.Int).Value = stock;
                cmd.Parameters.Add("@c", SqlDbType.Int).Value = cmbCategoria.SelectedValue;

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Producto guardado correctamente ✅");

            ProductoGuardado?.Invoke();
            Close();
        }
    }
}
