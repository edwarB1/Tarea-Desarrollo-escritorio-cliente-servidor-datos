using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Pantallas_Sistema_facturación
{
    public class frmFacturas : Form
    {
        #region Controles

        private TextBox txtNumeroFactura;
        private TextBox txtDescuento;
        private TextBox txtIVA;
        private TextBox txtTotal;
        private ComboBox cmbCliente;
        private ComboBox cmbEmpleado;
        private DateTimePicker dtpFechaRegistro;
        private DateTimePicker dtpFechaFactura;
        private DataGridView dgvDetalle;
        private Button btnGuardar;
        private Button btnCancelar;
        private ErrorProvider errorProvider1;
        private Panel panelCardDatos;
        private Panel panelCardDetalle;

        #endregion

        #region Propiedades

        public bool EsEdicion { get; set; }
        public int IdFactura { get; set; }

        #endregion

        #region Constructor

        public frmFacturas()
        {
            InicializarComponentes();
            CargarCombosDesdeBD();

            txtIVA.Text = "19";
            txtDescuento.Text = "0";

            dgvDetalle.CellValueChanged += dgvDetalle_CellValueChanged;
            dgvDetalle.RowsRemoved += (s, e) => CalcularTotales();
            txtDescuento.TextChanged += (s, e) => CalcularTotales();
        }

        #endregion

        #region UI (NO MODIFICADO)

        private void InicializarComponentes()
        {
            Text = "Facturación";
            ClientSize = new Size(960, 760);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(232, 241, 255);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            AutoScroll = true;

            errorProvider1 = new ErrorProvider { ContainerControl = this };

            panelCardDatos = CrearCard(new Size(900, 240), new Point(30, 60));
            panelCardDetalle = CrearCard(new Size(900, 340), new Point(30, 320));

            txtNumeroFactura = CrearTextBox(25, 45, 180);
            cmbCliente = CrearComboBox(240, 45, 240);
            cmbEmpleado = CrearComboBox(500, 45, 240);
            txtDescuento = CrearTextBox(440, 122, 90);
            txtIVA = CrearTextBox(550, 122, 90);
            txtTotal = CrearTextBox(660, 122, 120);
            txtTotal.ReadOnly = true;

            dtpFechaRegistro = new DateTimePicker { Location = new Point(25, 122), Width = 180 };
            dtpFechaFactura = new DateTimePicker { Location = new Point(240, 122), Width = 180 };

            panelCardDatos.Controls.AddRange(new Control[]
            {
                CrearLabel("Nro Factura",25,25), txtNumeroFactura,
                CrearLabel("Cliente",240,25), cmbCliente,
                CrearLabel("Empleado",500,25), cmbEmpleado,
                CrearLabel("Fecha Registro",25,100), dtpFechaRegistro,
                CrearLabel("Fecha Factura",240,100), dtpFechaFactura,
                CrearLabel("Descuento",440,100), txtDescuento,
                CrearLabel("IVA (%)",550,100), txtIVA,
                CrearLabel("Total",660,100), txtTotal
            });

            dgvDetalle = new DataGridView
            {
                Location = new Point(20, 45),
                Size = new Size(860, 260),
                AllowUserToAddRows = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            panelCardDetalle.Controls.Add(dgvDetalle);

            btnGuardar = CrearBoton("Guardar", new Point(350, 690), Color.FromArgb(86, 128, 255), Color.White);
            btnCancelar = CrearBoton("Cancelar", new Point(510, 690), Color.LightGray, Color.Black);

            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                panelCardDatos,
                panelCardDetalle,
                btnGuardar,
                btnCancelar
            });
        }

        #endregion

        #region Base de Datos

        private void CargarCombosDesdeBD()
        {
            using (SqlConnection cn = Conexion.Abrir())
            {
                DataTable dtCli = new DataTable();
                new SqlDataAdapter("SELECT IdCliente, Nombre FROM Clientes", cn).Fill(dtCli);
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";
                cmbCliente.DataSource = dtCli;

                DataTable dtEmp = new DataTable();
                new SqlDataAdapter("SELECT IdEmpleado, Nombre FROM Empleados", cn).Fill(dtEmp);
                cmbEmpleado.DisplayMember = "Nombre";
                cmbEmpleado.ValueMember = "IdEmpleado";
                cmbEmpleado.DataSource = dtEmp;

                DataTable dtProd = new DataTable();
                new SqlDataAdapter("SELECT IdProducto, Nombre, Precio FROM Productos", cn).Fill(dtProd);

                dgvDetalle.Columns.Clear();
                dgvDetalle.Columns.Add(new DataGridViewComboBoxColumn
                {
                    HeaderText = "Producto",
                    DataSource = dtProd,
                    DisplayMember = "Nombre",
                    ValueMember = "IdProducto",
                    Name = "Producto"
                });

                dgvDetalle.Columns.Add("Precio", "Precio");
                dgvDetalle.Columns.Add("Cantidad", "Cantidad");
                dgvDetalle.Columns.Add("Subtotal", "Subtotal");
            }
        }


        public void CargarFacturaDesdeBD(int idFactura)
        {
            EsEdicion = true;
            IdFactura = idFactura;

            using (SqlConnection cn = Conexion.Abrir())
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT NumeroFactura, FechaRegistro, FechaFactura,
               IdCliente, IdEmpleado, Descuento, IVA, Total
        FROM Facturas 
        WHERE IdFactura = @id", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idFactura;

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                    {
                        MessageBox.Show("No se encontró la factura.");
                        return;
                    }

                    txtNumeroFactura.Text = dr["NumeroFactura"].ToString();
                    txtNumeroFactura.Enabled = false;

                    dtpFechaRegistro.Value = Convert.ToDateTime(dr["FechaRegistro"]);
                    dtpFechaFactura.Value = Convert.ToDateTime(dr["FechaFactura"]);

                    int idCliente = Convert.ToInt32(dr["IdCliente"]);
                    int idEmpleado = Convert.ToInt32(dr["IdEmpleado"]);

                    txtDescuento.Text = Convert.ToDecimal(dr["Descuento"]).ToString("N2");
                    txtIVA.Text = Convert.ToDecimal(dr["IVA"]).ToString("N2");
                    txtTotal.Text = Convert.ToDecimal(dr["Total"]).ToString("N2");

                    
                    if (cmbCliente.DataSource != null)
                        cmbCliente.SelectedValue = idCliente;

                    if (cmbEmpleado.DataSource != null)
                        cmbEmpleado.SelectedValue = idEmpleado;
                }
            }

            
            using (SqlConnection cn2 = Conexion.Abrir())
            using (SqlCommand cmdDet = new SqlCommand(@"
        SELECT IdProducto, PrecioUnitario, Cantidad, Total
        FROM DetalleFacturas 
        WHERE IdFactura = @id", cn2))
            {
                cmdDet.Parameters.Add("@id", SqlDbType.Int).Value = idFactura;

                using (SqlDataReader drDet = cmdDet.ExecuteReader())
                {
                    dgvDetalle.Rows.Clear();

                    while (drDet.Read())
                    {
                        int idProducto = Convert.ToInt32(drDet["IdProducto"]);
                        decimal precio = Convert.ToDecimal(drDet["PrecioUnitario"]);
                        int cantidad = Convert.ToInt32(drDet["Cantidad"]);
                        decimal total = Convert.ToDecimal(drDet["Total"]);

                        dgvDetalle.Rows.Add(
                            idProducto,
                            precio.ToString("N2"),
                            cantidad,
                            total.ToString("N2")
                        );
                    }
                }
            }

            CalcularTotales();
        }
        #endregion

        #region Cálculos y Guardar

        private void dgvDetalle_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == dgvDetalle.Columns["Producto"].Index)
            {
                using (SqlConnection cn = Conexion.Abrir())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Precio FROM Productos WHERE IdProducto=@id", cn))
                {
                    cmd.Parameters.AddWithValue("@id",
                        dgvDetalle.Rows[e.RowIndex].Cells["Producto"].Value);

                    object precio = cmd.ExecuteScalar();

                    if (precio != null)
                    {
                        dgvDetalle.Rows[e.RowIndex].Cells["Precio"].Value =
                            Convert.ToDecimal(precio).ToString("N2");
                        dgvDetalle.Rows[e.RowIndex].Cells["Cantidad"].Value = "1";
                    }
                }
            }

            CalcularTotales();
        }

        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;

                if (decimal.TryParse(Convert.ToString(row.Cells["Precio"].Value), out decimal precio) &&
                    decimal.TryParse(Convert.ToString(row.Cells["Cantidad"].Value), out decimal cant))
                {
                    decimal sub = precio * cant;
                    row.Cells["Subtotal"].Value = sub.ToString("N2");
                    subtotal += sub;
                }
            }

            decimal descuento = decimal.TryParse(txtDescuento.Text, out var d) ? d : 0;
            decimal iva = subtotal * 19 / 100;

            decimal total = subtotal + iva - descuento;

            txtTotal.Text = total.ToString("N2");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbEmpleado.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar cliente y empleado.");
                return;
            }

            if (!(cmbCliente.SelectedValue is int) || !(cmbEmpleado.SelectedValue is int))
            {
                MessageBox.Show("Error en selección de cliente o empleado.");
                return;
            }

            if (dgvDetalle.Rows.Count <= 1)
            {
                MessageBox.Show("Debe agregar al menos un producto.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroFactura.Text))
            {
                MessageBox.Show("Debe ingresar número de factura.");
                return;
            }

            decimal descuento = 0;
            decimal ivaPorcentaje = 19;

            decimal.TryParse(txtDescuento.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out descuento);
            decimal.TryParse(txtIVA.Text, NumberStyles.Any, CultureInfo.CurrentCulture, out ivaPorcentaje);

            decimal subTotal = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["Subtotal"].Value == null) continue;

                decimal.TryParse(
                    row.Cells["Subtotal"].Value.ToString(),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out decimal sub);

                subTotal += sub;
            }

            decimal ivaValor = subTotal * ivaPorcentaje / 100;
            decimal total = subTotal + ivaValor - descuento;

            using (SqlConnection cn = Conexion.Abrir())
            using (SqlTransaction tran = cn.BeginTransaction())
            {
                try
                {
                    SqlCommand cmd;

                    if (EsEdicion)
                    {
                        cmd = new SqlCommand(@"
                UPDATE Facturas SET
                    FechaRegistro=@fechaRegistro,
                    FechaFactura=@fechaFactura,
                    IdCliente=@cliente,
                    IdEmpleado=@empleado,
                    SubTotal=@subTotal,
                    IVA=@iva,
                    Descuento=@descuento,
                    Total=@total
                WHERE IdFactura=@id", cn, tran);

                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = IdFactura;
                    }
                    else
                    {
                        cmd = new SqlCommand(@"
                INSERT INTO Facturas
                (NumeroFactura, FechaRegistro, FechaFactura, IdCliente, IdEmpleado,
                 SubTotal, IVA, Descuento, Total)
                VALUES
                (@numero,@fechaRegistro,@fechaFactura,@cliente,@empleado,
                 @subTotal,@iva,@descuento,@total);
                 SELECT SCOPE_IDENTITY();", cn, tran);

                        cmd.Parameters.Add("@numero", SqlDbType.NVarChar, 50).Value =
                            txtNumeroFactura.Text.Trim();
                    }

                    cmd.Parameters.Add("@fechaRegistro", SqlDbType.DateTime).Value = dtpFechaRegistro.Value;
                    cmd.Parameters.Add("@fechaFactura", SqlDbType.DateTime).Value = dtpFechaFactura.Value;
                    cmd.Parameters.Add("@cliente", SqlDbType.Int).Value = (int)cmbCliente.SelectedValue;
                    cmd.Parameters.Add("@empleado", SqlDbType.Int).Value = (int)cmbEmpleado.SelectedValue;

                    cmd.Parameters.Add("@subTotal", SqlDbType.Decimal).Value = subTotal;
                    cmd.Parameters["@subTotal"].Precision = 10;
                    cmd.Parameters["@subTotal"].Scale = 2;

                    cmd.Parameters.Add("@iva", SqlDbType.Decimal).Value = ivaValor;
                    cmd.Parameters["@iva"].Precision = 10;
                    cmd.Parameters["@iva"].Scale = 2;

                    cmd.Parameters.Add("@descuento", SqlDbType.Decimal).Value = descuento;
                    cmd.Parameters["@descuento"].Precision = 10;
                    cmd.Parameters["@descuento"].Scale = 2;

                    cmd.Parameters.Add("@total", SqlDbType.Decimal).Value = total;
                    cmd.Parameters["@total"].Precision = 10;
                    cmd.Parameters["@total"].Scale = 2;

                    if (EsEdicion)
                    {
                        cmd.ExecuteNonQuery();

                        SqlCommand deleteDetalle = new SqlCommand(
                            "DELETE FROM DetalleFacturas WHERE IdFactura=@id",
                            cn, tran);

                        deleteDetalle.Parameters.Add("@id", SqlDbType.Int).Value = IdFactura;
                        deleteDetalle.ExecuteNonQuery();
                    }
                    else
                    {
                        IdFactura = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    foreach (DataGridViewRow row in dgvDetalle.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (row.Cells["Producto"].Value == null) continue;

                        decimal.TryParse(row.Cells["Precio"].Value?.ToString(),
                            NumberStyles.Any, CultureInfo.CurrentCulture, out decimal precio);

                        decimal.TryParse(row.Cells["Cantidad"].Value?.ToString(),
                            NumberStyles.Any, CultureInfo.CurrentCulture, out decimal cantidad);

                        decimal totalDetalle = precio * cantidad;

                        SqlCommand cmdDetalle = new SqlCommand(@"
                INSERT INTO DetalleFacturas
                (IdFactura, IdProducto, Cantidad, PrecioUnitario, Total)
                VALUES
                (@factura,@producto,@cantidad,@precio,@total)", cn, tran);

                        cmdDetalle.Parameters.Add("@factura", SqlDbType.Int).Value = IdFactura;
                        cmdDetalle.Parameters.Add("@producto", SqlDbType.Int).Value =
                            Convert.ToInt32(row.Cells["Producto"].Value);

                        cmdDetalle.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;

                        cmdDetalle.Parameters.Add("@precio", SqlDbType.Decimal).Value = precio;
                        cmdDetalle.Parameters["@precio"].Precision = 10;
                        cmdDetalle.Parameters["@precio"].Scale = 2;

                        cmdDetalle.Parameters.Add("@total", SqlDbType.Decimal).Value = totalDetalle;
                        cmdDetalle.Parameters["@total"].Precision = 10;
                        cmdDetalle.Parameters["@total"].Scale = 2;

                        cmdDetalle.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Factura guardada correctamente ✅");
                    Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("ERROR SQL REAL:\n\n" + ex.Message);
                }
            }
        }

        #endregion

        #region Helpers UI

        private Panel CrearCard(Size size, Point location)
        {
            Panel panel = new Panel { Size = size, Location = location, BackColor = Color.White };
            panel.Paint += (s, e) =>
            {
                int r = 25;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, r, r, 180, 90);
                path.AddArc(panel.Width - r, 0, r, r, 270, 90);
                path.AddArc(panel.Width - r, panel.Height - r, r, r, 0, 90);
                path.AddArc(0, panel.Height - r, r, r, 90, 90);
                path.CloseFigure();
                panel.Region = new Region(path);
            };
            return panel;
        }

        private Label CrearLabel(string t, int x, int y)
            => new Label { Text = t, Location = new Point(x, y), AutoSize = true };

        private TextBox CrearTextBox(int x, int y, int w)
            => new TextBox { Location = new Point(x, y), Width = w };

        private ComboBox CrearComboBox(int x, int y, int w)
            => new ComboBox { Location = new Point(x, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList };

        private Button CrearBoton(string t, Point p, Color b, Color f)
            => new Button { Text = t, Location = p, Size = new Size(130, 40), BackColor = b, ForeColor = f };

        #endregion
    }
}
