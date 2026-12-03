namespace GimnasioFitzona
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpCliente;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEdad;
        private NumericUpDown nudEdad;
        private GroupBox grpPlan;
        private RadioButton rbBasico;
        private RadioButton rbEstandar;
        private RadioButton rbPremium;
        private GroupBox grpServicios;
        private CheckBox chkEntrenador;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;
        private GroupBox grpPago;
        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private RadioButton rbTransferencia;
        private Panel pnlResumen;
        private Label lblResumenTitulo;
        private Label lblSubtotalEtiqueta;
        private Label lblSubtotal;
        private Label lblDescuentoEtiqueta;
        private Label lblDescuento;
        private Label lblRecargoEtiqueta;
        private Label lblRecargo;
        private Label lblTotalEtiqueta;
        private Label lblTotal;
        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            grpCliente = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEdad = new Label();
            nudEdad = new NumericUpDown();
            grpPlan = new GroupBox();
            rbBasico = new RadioButton();
            rbEstandar = new RadioButton();
            rbPremium = new RadioButton();
            grpServicios = new GroupBox();
            chkEntrenador = new CheckBox();
            chkCasillero = new CheckBox();
            chkSpinning = new CheckBox();
            grpPago = new GroupBox();
            rbEfectivo = new RadioButton();
            rbTarjeta = new RadioButton();
            rbTransferencia = new RadioButton();
            pnlResumen = new Panel();
            lblResumenTitulo = new Label();
            lblSubtotalEtiqueta = new Label();
            lblSubtotal = new Label();
            lblDescuentoEtiqueta = new Label();
            lblDescuento = new Label();
            lblRecargoEtiqueta = new Label();
            lblRecargo = new Label();
            lblTotalEtiqueta = new Label();
            lblTotal = new Label();
            pnlBotones = new Panel();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();

            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();

            pnlEncabezado.BackColor = Color.RoyalBlue;
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(776, 78);

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(16, 8);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(174, 32);
            lblTitulo.Text = "GIMNASIO FITZONA";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(18, 45);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(210, 19);
            lblSubtitulo.Text = "Formulario de inscripción mensual";

            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Location = new Point(12, 102);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(372, 146);
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre completo:";

            txtNombre.Location = new Point(92, 27);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(260, 23);

            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(18, 68);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";

            txtTelefono.Location = new Point(92, 65);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(260, 23);

            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(18, 106);
            lblEdad.Name = "lblEdad";
            lblEdad.Text = "Edad:";

            nudEdad.Location = new Point(92, 103);
            nudEdad.Maximum = 80;
            nudEdad.Minimum = 14;
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(120, 23);
            nudEdad.Value = 14;

            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Location = new Point(396, 102);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(392, 146);
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";

            rbBasico.AutoSize = true;
            rbBasico.Location = new Point(18, 32);
            rbBasico.Name = "rbBasico";
            rbBasico.Text = "Básico - RD$ 1,200";

            rbEstandar.AutoSize = true;
            rbEstandar.Location = new Point(18, 65);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Text = "Estándar - RD$ 1,800";

            rbPremium.AutoSize = true;
            rbPremium.Location = new Point(18, 98);
            rbPremium.Name = "rbPremium";
            rbPremium.Text = "Premium - RD$ 2,500";

            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Enabled = false;
            grpServicios.Location = new Point(12, 260);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(372, 128);
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios adicionales";

            chkEntrenador.AutoSize = true;
            chkEntrenador.Location = new Point(18, 30);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Text = "Entrenador personal RD$ 1,000";

            chkCasillero.AutoSize = true;
            chkCasillero.Location = new Point(18, 62);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Text = "Casillero - RD$ 300";

            chkSpinning.AutoSize = true;
            chkSpinning.Location = new Point(18, 94);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Text = "Clases de spinning - RD$ 500";

            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Location = new Point(396, 260);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(392, 128);
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";

            rbEfectivo.AutoSize = true;
            rbEfectivo.Location = new Point(18, 30);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Text = "Efectivo - 5% descuento";

            rbTarjeta.AutoSize = true;
            rbTarjeta.Location = new Point(18, 62);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Text = "Tarjeta - 3% recargo";

            rbTransferencia.AutoSize = true;
            rbTransferencia.Location = new Point(18, 94);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Text = "Transferencia - sin cambio";

            pnlResumen.BackColor = Color.WhiteSmoke;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblTotalEtiqueta);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblRecargoEtiqueta);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblDescuentoEtiqueta);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblSubtotalEtiqueta);
            pnlResumen.Controls.Add(lblResumenTitulo);
            pnlResumen.Location = new Point(12, 400);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(372, 150);
            pnlResumen.Visible = false;

            lblResumenTitulo.AutoSize = true;
            lblResumenTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumenTitulo.Location = new Point(12, 10);
            lblResumenTitulo.Name = "lblResumenTitulo";
            lblResumenTitulo.Text = "Resumen del pago";

            lblSubtotalEtiqueta.AutoSize = true;
            lblSubtotalEtiqueta.Location = new Point(12, 42);
            lblSubtotalEtiqueta.Name = "lblSubtotalEtiqueta";
            lblSubtotalEtiqueta.Text = "Subtotal:";

            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(275, 42);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Text = "0.00";

            lblDescuentoEtiqueta.AutoSize = true;
            lblDescuentoEtiqueta.Location = new Point(12, 70);
            lblDescuentoEtiqueta.Name = "lblDescuentoEtiqueta";
            lblDescuentoEtiqueta.Text = "Descuento:";

            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(275, 70);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Text = "0.00";

            lblRecargoEtiqueta.AutoSize = true;
            lblRecargoEtiqueta.Location = new Point(12, 98);
            lblRecargoEtiqueta.Name = "lblRecargoEtiqueta";
            lblRecargoEtiqueta.Text = "Recargo:";

            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(275, 98);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Text = "0.00";

            lblTotalEtiqueta.AutoSize = true;
            lblTotalEtiqueta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalEtiqueta.Location = new Point(12, 126);
            lblTotalEtiqueta.Name = "lblTotalEtiqueta";
            lblTotalEtiqueta.Text = "Total:";

            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(275, 126);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "0.00";

            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(396, 400);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(392, 150);

            btnCalcular.Location = new Point(18, 18);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(356, 38);
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;

            btnLimpiar.Location = new Point(18, 65);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(356, 38);
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;

            btnSalir.Location = new Point(18, 112);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(356, 38);
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 562);
            Controls.Add(pnlBotones);
            Controls.Add(pnlResumen);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inscripción Gimnasio FitZona";

            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
