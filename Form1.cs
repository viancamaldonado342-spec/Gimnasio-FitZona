namespace GimnasioFitzona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            rbBasico.CheckedChanged += Plan_CheckedChanged;
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            rbPremium.CheckedChanged += Plan_CheckedChanged;

            ConfigurarDisenoLila();
        }

        private void ConfigurarDisenoLila()
        {
            Text = "GIMNASIO FITZONA - Inscripción";
            BackColor = Color.FromArgb(248, 245, 252);
            ClientSize = new Size(650, 530);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Size = new Size(626, 68);
            pnlEncabezado.BackColor = Color.FromArgb(116, 78, 168);

            lblTitulo.AutoSize = false;
            lblTitulo.Location = new Point(0, 8);
            lblTitulo.Size = new Size(pnlEncabezado.Width, 32);
            lblTitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitulo.AutoSize = false;
            lblSubtitulo.Location = new Point(0, 40);
            lblSubtitulo.Size = new Size(pnlEncabezado.Width, 20);
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(238, 232, 248);
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            grpCliente.Location = new Point(12, 88);
            grpCliente.Size = new Size(626, 82);
            grpCliente.BackColor = Color.White;

            lblNombre.Location = new Point(16, 28);
            txtNombre.Location = new Point(145, 24);
            txtNombre.Size = new Size(225, 23);

            lblTelefono.Location = new Point(16, 56);
            txtTelefono.Location = new Point(145, 52);
            txtTelefono.Size = new Size(225, 23);

            lblEdad.Location = new Point(400, 56);
            nudEdad.Location = new Point(445, 52);
            nudEdad.Size = new Size(80, 23);

            grpPlan.Location = new Point(12, 178);
            grpPlan.Size = new Size(198, 132);
            grpPlan.BackColor = Color.White;

            grpServicios.Location = new Point(226, 178);
            grpServicios.Size = new Size(198, 132);
            grpServicios.BackColor = Color.White;
            grpServicios.ForeColor = Color.Black;

            Font fuenteServicios = new Font("Segoe UI", 8F);

            chkEntrenador.ForeColor = Color.Black;
            chkEntrenador.Font = fuenteServicios;
            chkEntrenador.AutoSize = false;
            chkEntrenador.Location = new Point(8, 30);
            chkEntrenador.Size = new Size(190, 20);
            chkEntrenador.TextAlign = ContentAlignment.MiddleLeft;

            chkCasillero.ForeColor = Color.Black;
            chkCasillero.Font = fuenteServicios;
            chkCasillero.AutoSize = false;
            chkCasillero.Location = new Point(10, 63);
            chkCasillero.Size = new Size(184, 20);

            chkSpinning.ForeColor = Color.Black;
            chkSpinning.Font = fuenteServicios;
            chkSpinning.AutoSize = false;
            chkSpinning.Location = new Point(10, 96);
            chkSpinning.Size = new Size(184, 20);

            grpPago.Location = new Point(440, 178);
            grpPago.Size = new Size(198, 132);
            grpPago.BackColor = Color.White;

            rbBasico.Location = new Point(18, 30);
            rbEstandar.Location = new Point(18, 63);
            rbPremium.Location = new Point(18, 96);

            chkEntrenador.Location = new Point(8, 30);
            chkCasillero.Location = new Point(10, 63);
            chkSpinning.Location = new Point(10, 96);

            rbEfectivo.Location = new Point(18, 30);
            rbTarjeta.Location = new Point(18, 63);
            rbTransferencia.Location = new Point(18, 96);

            pnlResumen.Location = new Point(12, 322);
            pnlResumen.Size = new Size(626, 126);
            pnlResumen.BackColor = Color.FromArgb(243, 237, 250);

            lblResumenTitulo.Location = new Point(12, 8);
            lblResumenTitulo.Visible = false;

            lblSubtotalEtiqueta.Location = new Point(16, 24);
            lblSubtotal.Location = new Point(250, 24);

            lblDescuentoEtiqueta.Location = new Point(16, 52);
            lblDescuento.Location = new Point(250, 52);

            lblRecargoEtiqueta.Location = new Point(16, 80);
            lblRecargo.Location = new Point(250, 80);

            lblTotalEtiqueta.Location = new Point(16, 104);
            lblTotal.Location = new Point(250, 104);

            pnlBotones.Location = new Point(12, 458);
            pnlBotones.Size = new Size(626, 58);

            btnCalcular.Location = new Point(115, 10);
            btnCalcular.Size = new Size(120, 34);
            btnLimpiar.Location = new Point(255, 10);
            btnLimpiar.Size = new Size(120, 34);
            btnSalir.Location = new Point(395, 10);
            btnSalir.Size = new Size(120, 34);

            Color morado = Color.FromArgb(112, 72, 174);
            foreach (Button boton in new[] { btnCalcular, btnLimpiar, btnSalir })
            {
                boton.FlatStyle = FlatStyle.Flat;
                boton.FlatAppearance.BorderSize = 1;
                boton.FlatAppearance.BorderColor = morado;
                boton.BackColor = Color.FromArgb(248, 245, 252);
                boton.ForeColor = Color.FromArgb(76, 51, 122);
            }

            btnCalcular.BackColor = morado;
            btnCalcular.ForeColor = Color.White;
        }

        private void Plan_CheckedChanged(object? sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del cliente.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Ingrese el teléfono del cliente.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Seleccione un plan.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Seleccione una forma de pago.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = 0;

            if (rbBasico.Checked)
            {
                subtotal = 1200;
            }
            else if (rbEstandar.Checked)
            {
                subtotal = 1800;
            }
            else if (rbPremium.Checked)
            {
                subtotal = 2500;
            }

            if (chkEntrenador.Checked)
            {
                subtotal += 1000;
            }

            if (chkCasillero.Checked)
            {
                subtotal += 300;
            }

            if (chkSpinning.Checked)
            {
                subtotal += 500;
            }

            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = $"RD$ {subtotal:F2}";
            lblDescuento.Text = $"RD$ {descuento:F2}";
            lblRecargo.Text = $"RD$ {recargo:F2}";
            lblTotalEtiqueta.Text = "TOTAL A PAGAR:";
            lblTotalEtiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Text = $"RD$ {total:F2}";
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 14;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotalEtiqueta.Text = "Total:";
            lblTotalEtiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Text = "RD$ 0.00";
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
