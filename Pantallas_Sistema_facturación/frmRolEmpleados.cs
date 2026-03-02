using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmRolEmpleados : Form
    {
        private DataGridView dgvRoles;
        private TextBox txtNombreRol;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblModo;

        private int indiceSeleccionado = -1;

        private string cadenaConexion =
            @"Server=(localdb)\MSSQLLocalDB;Database=SistemaFacturacion;Integrated Security=true;";

        public frmRolEmpleados()
        {
            InicializarComponentes();
            Load += FrmRolEmpleados_Load;
        }

        private void InicializarComponentes()
        {
            Text = "Gestión de Roles";
            Size = new Size(650, 500);
            StartPosition = FormStartPosition.CenterScreen;

            Label lblTitulo = new Label
            {
                Text = "Roles de Empleados",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 20)
            };

            lblModo = new Label
            {
                Text = "Modo: Crear nuevo rol",
                AutoSize = true,
                Location = new Point(30, 60)
            };

            Label lblNombre = new Label
            {
                Text = "Nombre del Rol:",
                AutoSize = true,
                Location = new Point(30, 100)
            };

            txtNombreRol = new TextBox
            {
                Location = new Point(170, 95),
                Width = 250
            };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(450, 92),
                Width = 100
            };
            btnGuardar.Click += BtnGuardar_Click;

            dgvRoles = new DataGridView
            {
                Location = new Point(30, 150),
                Size = new Size(580, 250),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvRoles.CellClick += DgvRoles_CellClick;

            btnEliminar = new Button
            {
                Text = "Eliminar",
                Location = new Point(260, 420),
                Width = 120
            };
            btnEliminar.Click += BtnEliminar_Click;

            Controls.Add(lblTitulo);
            Controls.Add(lblModo);
            Controls.Add(lblNombre);
            Controls.Add(txtNombreRol);
            Controls.Add(btnGuardar);
            Controls.Add(dgvRoles);
            Controls.Add(btnEliminar);
        }

        private void FrmRolEmpleados_Load(object sender, EventArgs e)
        {
            CargarRoles();
        }

        private void CargarRoles()
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "SELECT IdRol, NombreRol FROM RolesEmpleados";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRoles.DataSource = dt;
            }
        }

        private void InsertarRol()
        {
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "INSERT INTO RolesEmpleados (NombreRol) VALUES (@NombreRol)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreRol", txtNombreRol.Text);
                cmd.ExecuteNonQuery();
            }

            CargarRoles();
        }

        private void ActualizarRol()
        {
            int id = Convert.ToInt32(dgvRoles.Rows[indiceSeleccionado].Cells["IdRol"].Value);

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "UPDATE RolesEmpleados SET NombreRol=@NombreRol WHERE IdRol=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NombreRol", txtNombreRol.Text);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }

            CargarRoles();
        }

        private void EliminarRol()
        {
            if (dgvRoles.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un rol para eliminar.");
                return;
            }

            int id = Convert.ToInt32(dgvRoles.CurrentRow.Cells["IdRol"].Value);

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                string query = "DELETE FROM RolesEmpleados WHERE IdRol=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                try
                {
                    int filasAfectadas = cmd.ExecuteNonQuery();

                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Rol eliminado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el rol.");
                    }
                }
                catch (SqlException)
                {
                    MessageBox.Show("No se puede eliminar el rol porque está siendo utilizado en otra tabla.");
                }
            }

            CargarRoles();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombreRol.Text))
            {
                MessageBox.Show("Ingrese el nombre del rol");
                return;
            }

            if (indiceSeleccionado == -1)
                InsertarRol();
            else
                ActualizarRol();

            Limpiar();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado < 0)
            {
                MessageBox.Show("Seleccione un rol");
                return;
            }

            EliminarRol();
            Limpiar();
        }

        private void DgvRoles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            indiceSeleccionado = e.RowIndex;
            txtNombreRol.Text =
                dgvRoles.Rows[e.RowIndex].Cells["NombreRol"].Value.ToString();

            lblModo.Text = "Modo: Editando rol";
            btnGuardar.Text = "Actualizar";
        }

        private void Limpiar()
        {
            txtNombreRol.Clear();
            indiceSeleccionado = -1;
            btnGuardar.Text = "Guardar";
            lblModo.Text = "Modo: Crear nuevo rol";
        }
    }
}