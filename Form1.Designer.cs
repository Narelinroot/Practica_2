namespace FitZona_Narelin_Vittini
    {
    partial class Form1
        {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private GroupBox grpCliente;
        private GroupBox grpPlan;
        private GroupBox grpServicios;
        private GroupBox grpPago;
        private Panel pnlResumen;
        private Panel pnlBotones;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private NumericUpDown nudEdad;
        private RadioButton rbBasico;
        private RadioButton rbEstandar;
        private RadioButton rbPremium;
        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private RadioButton rbTransferencia;
        private CheckBox chkEntrenador;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;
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
            lblSubtitulo = new Label();
            lblTitulo = new Label();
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
            lblSubtotalTexto = new Label();
            lblDescuentoTexto = new Label();
            lblRecargoTexto = new Label();
            lblTotalTexto = new Label();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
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
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(250, 214, 231);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(-6, 2);
            pnlEncabezado.Margin = new Padding(3, 4, 3, 4);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(837, 129);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Pristina", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.Black;
            lblSubtitulo.Location = new Point(270, 91);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(261, 27);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            lblSubtitulo.Click += lblSubtitulo_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Kunstler Script", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(161, 5);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(480, 86);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Gimnasio Fitzona";
            // 
            // grpCliente
            // 
            grpCliente.BackColor = Color.FromArgb(235, 225, 250);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCliente.ForeColor = Color.Black;
            grpCliente.Location = new Point(23, 167);
            grpCliente.Margin = new Padding(3, 4, 3, 4);
            grpCliente.Name = "grpCliente";
            grpCliente.Padding = new Padding(3, 4, 3, 4);
            grpCliente.Size = new Size(774, 148);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(10, 39);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(154, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(170, 36);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(573, 28);
            txtNombre.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(21, 96);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(80, 20);
            lblTelefono.TabIndex = 2;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(170, 88);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(244, 28);
            txtTelefono.TabIndex = 3;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(469, 92);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(54, 20);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(528, 90);
            nudEdad.Margin = new Padding(3, 21, 3, 21);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(84, 28);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // grpPlan
            // 
            grpPlan.BackColor = Color.FromArgb(250, 214, 231);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPlan.ForeColor = Color.FromArgb(45, 45, 45);
            grpPlan.Location = new Point(23, 333);
            grpPlan.Margin = new Padding(3, 4, 3, 4);
            grpPlan.Name = "grpPlan";
            grpPlan.Padding = new Padding(3, 4, 3, 4);
            grpPlan.Size = new Size(248, 181);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbBasico.Location = new Point(17, 43);
            rbBasico.Margin = new Padding(3, 4, 3, 4);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(171, 23);
            rbBasico.TabIndex = 0;
            rbBasico.Text = "Básico - RD$ 1,200";
            rbBasico.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbEstandar.Location = new Point(17, 85);
            rbEstandar.Margin = new Padding(3, 4, 3, 4);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(187, 23);
            rbEstandar.TabIndex = 1;
            rbEstandar.Text = "Estándar - RD$ 1,800";
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbPremium.Location = new Point(17, 128);
            rbPremium.Margin = new Padding(3, 4, 3, 4);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(191, 23);
            rbPremium.TabIndex = 2;
            rbPremium.Text = "Premium - RD$ 2,500";
            rbPremium.CheckedChanged += Plan_CheckedChanged;
            // 
            // grpServicios
            // 
            grpServicios.BackColor = Color.FromArgb(235, 225, 250);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Enabled = false;
            grpServicios.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpServicios.ForeColor = Color.Black;
            grpServicios.Location = new Point(285, 333);
            grpServicios.Margin = new Padding(3, 4, 3, 4);
            grpServicios.Name = "grpServicios";
            grpServicios.Padding = new Padding(3, 4, 3, 4);
            grpServicios.Size = new Size(263, 181);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios adicionales";
            grpServicios.Enter += grpServicios_Enter;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.ForeColor = Color.Black;
            chkEntrenador.Location = new Point(17, 43);
            chkEntrenador.Margin = new Padding(3, 4, 3, 4);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(248, 21);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal (RD$ 1,000)";
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkCasillero.Location = new Point(17, 85);
            chkCasillero.Margin = new Padding(3, 4, 3, 4);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(181, 23);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero (RD$ 300)";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            chkSpinning.ForeColor = Color.Black;
            chkSpinning.Location = new Point(17, 128);
            chkSpinning.Margin = new Padding(3, 4, 3, 4);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(248, 23);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning (RD$ 500)";
            // 
            // grpPago
            // 
            grpPago.BackColor = Color.FromArgb(250, 214, 231);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpPago.ForeColor = Color.FromArgb(45, 45, 45);
            grpPago.Location = new Point(561, 333);
            grpPago.Margin = new Padding(3, 4, 3, 4);
            grpPago.Name = "grpPago";
            grpPago.Padding = new Padding(3, 4, 3, 4);
            grpPago.Size = new Size(270, 181);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbEfectivo.Location = new Point(17, 43);
            rbEfectivo.Margin = new Padding(3, 4, 3, 4);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(230, 23);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.Text = "Efectivo (5% de descuento)";
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbTarjeta.Location = new Point(17, 85);
            rbTarjeta.Margin = new Padding(3, 4, 3, 4);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(205, 23);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.Text = "Tarjeta (3% de recargo)";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Font = new Font("Times New Roman", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbTransferencia.Location = new Point(17, 128);
            rbTransferencia.Margin = new Padding(3, 4, 3, 4);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(250, 19);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.Text = "Transferencia (sin descuento ni recargo)";
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(250, 214, 231);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblSubtotalTexto);
            pnlResumen.Controls.Add(lblDescuentoTexto);
            pnlResumen.Controls.Add(lblRecargoTexto);
            pnlResumen.Controls.Add(lblTotalTexto);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pnlResumen.Location = new Point(-6, 531);
            pnlResumen.Margin = new Padding(3, 4, 3, 4);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(837, 181);
            pnlResumen.TabIndex = 5;
            pnlResumen.Visible = false;
            pnlResumen.Paint += pnlResumen_Paint;
            // 
            // lblSubtotalTexto
            // 
            lblSubtotalTexto.AutoSize = true;
            lblSubtotalTexto.Location = new Point(25, 22);
            lblSubtotalTexto.Name = "lblSubtotalTexto";
            lblSubtotalTexto.Size = new Size(87, 23);
            lblSubtotalTexto.TabIndex = 1;
            lblSubtotalTexto.Text = "Subtotal:";
            // 
            // lblDescuentoTexto
            // 
            lblDescuentoTexto.AutoSize = true;
            lblDescuentoTexto.Location = new Point(25, 63);
            lblDescuentoTexto.Name = "lblDescuentoTexto";
            lblDescuentoTexto.Size = new Size(105, 23);
            lblDescuentoTexto.TabIndex = 2;
            lblDescuentoTexto.Text = "Descuento:";
            // 
            // lblRecargoTexto
            // 
            lblRecargoTexto.AutoSize = true;
            lblRecargoTexto.Location = new Point(28, 104);
            lblRecargoTexto.Name = "lblRecargoTexto";
            lblRecargoTexto.Size = new Size(88, 23);
            lblRecargoTexto.TabIndex = 3;
            lblRecargoTexto.Text = "Recargo:";
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTotalTexto.Location = new Point(17, 139);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(191, 26);
            lblTotalTexto.TabIndex = 4;
            lblTotalTexto.Text = "TOTAL A PAGAR:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtotal.Location = new Point(252, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(114, 31);
            lblSubtotal.TabIndex = 5;
            // 
            // lblDescuento
            // 
            lblDescuento.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescuento.Location = new Point(252, 53);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(114, 31);
            lblDescuento.TabIndex = 6;
            // 
            // lblRecargo
            // 
            lblRecargo.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecargo.Location = new Point(252, 94);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(114, 31);
            lblRecargo.TabIndex = 7;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Times New Roman", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(252, 139);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 25);
            lblTotal.TabIndex = 8;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(235, 225, 250);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Location = new Point(-5, 720);
            pnlBotones.Margin = new Padding(3, 4, 3, 4);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(836, 103);
            pnlBotones.TabIndex = 6;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.FromArgb(250, 214, 231);
            btnCalcular.FlatStyle = FlatStyle.Flat;
            btnCalcular.Font = new Font("Script MT Bold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.FromArgb(45, 45, 45);
            btnCalcular.Location = new Point(28, 25);
            btnCalcular.Margin = new Padding(3, 4, 3, 4);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(221, 53);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(250, 214, 231);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Script MT Bold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.FromArgb(45, 45, 45);
            btnLimpiar.Location = new Point(290, 25);
            btnLimpiar.Margin = new Padding(3, 4, 3, 4);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(223, 53);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(250, 214, 231);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Script MT Bold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSalir.ForeColor = Color.FromArgb(45, 45, 45);
            btnSalir.Location = new Point(559, 25);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(234, 53);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(823, 827);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpPlan);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FitZona - Inscripción";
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

        private static Label ConfigurarResultado(Label etiqueta, string nombre, Point ubicacion, Color color)
        {
            etiqueta.AutoSize = true;
            etiqueta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            etiqueta.ForeColor = color;
            etiqueta.Location = ubicacion;
            etiqueta.Name = nombre;
            etiqueta.Text = "RD$ 0.00";
            return etiqueta;
        }

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblNombre;
        private Label lblTelefono;
        private Label lblEdad;
        private Label lblSubtotalTexto;
        private Label lblDescuentoTexto;
        private Label lblRecargoTexto;
        private Label lblTotalTexto;

        #endregion
        }
    }
