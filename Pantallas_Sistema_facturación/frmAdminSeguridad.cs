using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmAdminSeguridad : Form
    {
        private DataGridView dgvUsuarios;

        private Label lblTitulo, lblUsuario, lblClave, lblEmpleado, lblEstado;
        private TextBox txtUsuario, txtClave;
        private ComboBox cmbEmpleado;
        private CheckBox chkActivo;

        private Button btnGuardar, btnEditar, btnEliminar;

        private int idUsuarioSeleccionado = 0;

        public frmAdminSeguridad()
        {
            InicializarComponentes();
            CargarEmpleados();
            CargarUsuarios();
        }

        private void InicializarComponentes()
        {
            Text = "Administración de Usuarios";
            Size = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            lblTitulo = new Label()
            {
                Text = "Administración de Usuarios",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(86, 128, 233),
                Location = new Point(30, 20),
                AutoSize = true
            };

            lblUsuario = new Label() { Text = "Usuario:", Location = new Point(40, 80), AutoSize = true };
            lblClave = new Label() { Text = "Clave:", Location = new Point(40, 120), AutoSize = true };
            lblEmpleado = new Label() { Text = "Empleado:", Location = new Point(40, 160), AutoSize = true };
            lblEstado = new Label() { Text = "Activo:", Location = new Point(40, 200), AutoSize = true };

            txtUsuario = new TextBox() { Location = new Point(150, 75), Width = 220 };
            txtClave = new TextBox() { Location = new Point(150, 115), Width = 220 };
            txtClave.UseSystemPasswordChar = false; 

            cmbEmpleado = new ComboBox()
            {
                Location = new Point(150, 155),
                Width = 220,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            chkActivo = new CheckBox()
            {
                Location = new Point(150, 200),
                Text = "Usuario activo",
                AutoSize = true,
                Checked = true
            };

            btnGuardar = new Button() { Text = "Guardar", Location = new Point(420, 75), Width = 140 };
            btnEditar = new Button() { Text = "Editar", Location = new Point(420, 115), Width = 140 };
            btnEliminar = new Button() { Text = "Eliminar", Location = new Point(420, 155), Width = 140 };

            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            dgvUsuarios = new DataGridView()
            {
                Location = new Point(40, 250),
                Size = new Size(800, 230),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            dgvUsuarios.Columns.Clear();

            dgvUsuarios.Columns.Add("IdUsuario", "ID");
            dgvUsuarios.Columns["IdUsuario"].Visible = false;

            dgvUsuarios.Columns.Add("Usuario", "Usuario");
            dgvUsuarios.Columns.Add("Clave", "Clave");

            dgvUsuarios.Columns.Add("IdEmpleado", "IdEmpleado");
            dgvUsuarios.Columns["IdEmpleado"].Visible = false;

            dgvUsuarios.Columns.Add("Empleado", "Empleado");
            dgvUsuarios.Columns.Add("Estado", "Activo");

            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblUsuario, lblClave, lblEmpleado, lblEstado,
                txtUsuario, txtClave, cmbEmpleado, chkActivo,
                btnGuardar, btnEditar, btnEliminar,
                dgvUsuarios
            });
        }

        private void CargarEmpleados()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdEmpleado, Nombre FROM Empleados", cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmpleado.DataSource = dt;
                cmbEmpleado.DisplayMember = "Nombre";
                cmbEmpleado.ValueMember = "IdEmpleado";
            }
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.Rows.Clear();

            using (SqlConnection cn = Conexion.Abrir())
            {
                string query = @"
                    SELECT U.IdUsuario,
                           U.Usuario,
                           U.Clave,
                           U.IdEmpleado,
                           E.Nombre AS Empleado,
                           U.Estado
                    FROM Usuarios U
                    INNER JOIN Empleados E 
                        ON U.IdEmpleado = E.IdEmpleado";

                SqlCommand cmd = new SqlCommand(query, cn);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    dgvUsuarios.Rows.Add(
                        dr["IdUsuario"],
                        dr["Usuario"],
                        dr["Clave"],
                        dr["IdEmpleado"],
                        dr["Empleado"],
                        (bool)dr["Estado"] ? "Sí" : "No"
                    );
                }
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO Usuarios 
                      (Usuario, Clave, IdEmpleado, Estado)
                      VALUES (@u, @c, @emp, @est)", cn);

                cmd.Parameters.Add("@u", SqlDbType.NVarChar).Value = txtUsuario.Text.Trim();
                cmd.Parameters.Add("@c", SqlDbType.NVarChar).Value = txtClave.Text.Trim();
                cmd.Parameters.Add("@emp", SqlDbType.Int).Value = cmbEmpleado.SelectedValue;
                cmd.Parameters.Add("@est", SqlDbType.Bit).Value = chkActivo.Checked;

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Usuario creado correctamente ✅");
            LimpiarCampos();
            CargarUsuarios();
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE Usuarios SET 
                      Usuario=@u,
                      Clave=@c,
                      IdEmpleado=@emp,
                      Estado=@est
                      WHERE IdUsuario=@id", cn);

                cmd.Parameters.Add("@u", SqlDbType.NVarChar).Value = txtUsuario.Text.Trim();
                cmd.Parameters.Add("@c", SqlDbType.NVarChar).Value = txtClave.Text.Trim();
                cmd.Parameters.Add("@emp", SqlDbType.Int).Value = cmbEmpleado.SelectedValue;
                cmd.Parameters.Add("@est", SqlDbType.Bit).Value = chkActivo.Checked;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuarioSeleccionado;

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Usuario actualizado ✅");
            LimpiarCampos();
            CargarUsuarios();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (idUsuarioSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            using (SqlConnection cn = Conexion.Abrir())
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Usuarios WHERE IdUsuario=@id", cn);

                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idUsuarioSeleccionado;
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Usuario eliminado ✅");
            LimpiarCampos();
            CargarUsuarios();
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

                idUsuarioSeleccionado =
                    Convert.ToInt32(fila.Cells["IdUsuario"].Value);

                txtUsuario.Text = fila.Cells["Usuario"].Value.ToString();
                txtClave.Text = fila.Cells["Clave"].Value.ToString();

                cmbEmpleado.SelectedValue =
                    Convert.ToInt32(fila.Cells["IdEmpleado"].Value);

                chkActivo.Checked =
                    fila.Cells["Estado"].Value.ToString() == "Sí";
            }
        }

        private void LimpiarCampos()
        {
            txtUsuario.Clear();
            txtClave.Clear();
            chkActivo.Checked = true;
            idUsuarioSeleccionado = 0;
        }
    }
}