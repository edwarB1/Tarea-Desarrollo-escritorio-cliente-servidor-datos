using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmSeguridad : Form
    {
        private DataGridView dgvUsuarios;
        private ComboBox cmbEmpleado;
        private TextBox txtUsuario;
        private TextBox txtClave;
        private CheckBox chkActivo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCerrar;

        private int IdUsuarioActual = 0;

        public frmSeguridad()
        {
            Inicializar();
            CargarEmpleados();
            CargarUsuarios();
        }

        private void Inicializar()
        {
            Text = "Seguridad - Usuarios del sistema";
            Size = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;

            dgvUsuarios = new DataGridView
            {
                Location = new Point(30, 30),
                Size = new Size(820, 280),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false
            };

            dgvUsuarios.Columns.Add("IdUsuario", "IdUsuario");
            dgvUsuarios.Columns["IdUsuario"].Visible = false;
            dgvUsuarios.Columns.Add("Empleado", "Empleado");
            dgvUsuarios.Columns.Add("Usuario", "Usuario");
            dgvUsuarios.Columns.Add("Estado", "Estado");

            Label lblEmpleado = new Label
            {
                Text = "Empleado:",
                Location = new Point(30, 330),
                AutoSize = true
            };

            cmbEmpleado = new ComboBox
            {
                Location = new Point(120, 325),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblUsuario = new Label
            {
                Text = "Usuario:",
                Location = new Point(30, 370),
                AutoSize = true
            };

            txtUsuario = new TextBox
            {
                Location = new Point(120, 365),
                Width = 250
            };

            Label lblClave = new Label
            {
                Text = "Clave:",
                Location = new Point(30, 410),
                AutoSize = true
            };

            txtClave = new TextBox
            {
                Location = new Point(120, 405),
                Width = 250,
                UseSystemPasswordChar = true
            };

            chkActivo = new CheckBox
            {
                Text = "Activo",
                Location = new Point(120, 445),
                AutoSize = true
            };

            btnNuevo = new Button
            {
                Text = "Nuevo",
                Location = new Point(420, 325),
                Width = 100
            };

            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(420, 365),
                Width = 100
            };

            btnEliminar = new Button
            {
                Text = "Eliminar",
                Location = new Point(420, 405),
                Width = 100
            };

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Location = new Point(420, 445),
                Width = 100
            };

            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnCerrar.Click += (s, e) => Close();
            dgvUsuarios.CellClick += DgvUsuarios_CellClick;

            Controls.AddRange(new Control[]
            {
                dgvUsuarios,
                lblEmpleado, cmbEmpleado,
                lblUsuario, txtUsuario,
                lblClave, txtClave,
                chkActivo,
                btnNuevo, btnGuardar, btnEliminar, btnCerrar
            });
        }

        private void CargarEmpleados()
        {
            DataTable dt = SeguridadDatos.ListarEmpleados();
            cmbEmpleado.DataSource = dt;
            cmbEmpleado.DisplayMember = "Nombre";
            cmbEmpleado.ValueMember = "IdEmpleado";
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.Rows.Clear();

            DataTable dt = SeguridadDatos.ListarUsuarios();

            foreach (DataRow row in dt.Rows)
            {
                dgvUsuarios.Rows.Add(
                    row["IdUsuario"],
                    row["Empleado"],
                    row["Usuario"],
                    row["Estado"]
                );
            }

            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            IdUsuarioActual = 0;
            txtUsuario.Clear();
            txtClave.Clear();
            chkActivo.Checked = true;
            if (cmbEmpleado.Items.Count > 0)
            {
                cmbEmpleado.SelectedIndex = 0;
            }
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvUsuarios.CurrentRow == null)
                return;

            int idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);

            DataRow row = SeguridadDatos.ObtenerUsuarioPorId(idUsuario);
            if (row == null) return;

            IdUsuarioActual = Convert.ToInt32(row["IdUsuario"]);
            cmbEmpleado.SelectedValue = Convert.ToInt32(row["IdEmpleado"]);
            txtUsuario.Text = row["Usuario"].ToString();
            txtClave.Text = row["Clave"].ToString();
            chkActivo.Checked = Convert.ToInt32(row["Estado"]) == 1;
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtUsuario.Focus();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un empleado");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Usuario y Clave son obligatorios");
                return;
            }

            SeguridadDatos.GuardarUsuario(
                IdUsuarioActual == 0 ? (int?)null : IdUsuarioActual,
                Convert.ToInt32(cmbEmpleado.SelectedValue),
                txtUsuario.Text.Trim(),
                txtClave.Text.Trim(),
                chkActivo.Checked
            );

            MessageBox.Show("Usuario guardado correctamente");
            CargarUsuarios();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un usuario");
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);

            if (MessageBox.Show("¿Desea eliminar este usuario?", "Confirmar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SeguridadDatos.EliminarUsuario(id);
                MessageBox.Show("Usuario eliminado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se puede eliminar el usuario.\n" + ex.Message);
            }

            CargarUsuarios();
        }
    }
}

