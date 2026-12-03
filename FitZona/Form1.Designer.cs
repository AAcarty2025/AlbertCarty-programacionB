namespace FitZonaAlbert_Carty
{
    partial class frmGym
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            components = new System.ComponentModel.Container();
            pnlEncabezado = new Panel();
            label2 = new Label();
            label1 = new Label();
            grpCliente = new GroupBox();
            nudEdad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            grpPlan = new GroupBox();
            rbPremium = new RadioButton();
            rbEstandar = new RadioButton();
            rbBasico = new RadioButton();
            grpServicios = new GroupBox();
            chkSpinning = new CheckBox();
            chkCasillero = new CheckBox();
            chkEntrenador = new CheckBox();
            grpPago = new GroupBox();
            rbTransferencia = new RadioButton();
            rbTarjeta = new RadioButton();
            rbEfectivo = new RadioButton();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlResumen = new Panel();
            lblTotal = new Label();
            label9 = new Label();
            lblRecargo = new Label();
            lblDescuento = new Label();
            lblSubtotal = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            errorProvider1 = new ErrorProvider(components);
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlBotones.SuspendLayout();
            pnlResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(128, 64, 0);
            pnlEncabezado.BorderStyle = BorderStyle.Fixed3D;
            pnlEncabezado.Controls.Add(label2);
            pnlEncabezado.Controls.Add(label1);
            pnlEncabezado.Location = new Point(1, 1);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(914, 162);
            pnlEncabezado.TabIndex = 0;
            pnlEncabezado.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(227, 79);
            label2.Name = "label2";
            label2.Size = new Size(460, 35);
            label2.TabIndex = 1;
            label2.Text = "Formulario de inscripción mensual";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Symbol", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(182, 19);
            label1.Name = "label1";
            label1.Size = new Size(564, 70);
            label1.TabIndex = 0;
            label1.Text = "GIMNASIO  FIT  ZONA";
            // 
            // grpCliente
            // 
            grpCliente.BackColor = SystemColors.ButtonFace;
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(label5);
            grpCliente.Controls.Add(label4);
            grpCliente.Controls.Add(label3);
            grpCliente.Location = new Point(12, 180);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(890, 150);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del Cliente";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(640, 98);
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(231, 31);
            nudEdad.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(133, 98);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(439, 31);
            txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(218, 44);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(653, 31);
            txtNombre.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(578, 104);
            label5.Name = "label5";
            label5.Size = new Size(56, 25);
            label5.TabIndex = 2;
            label5.Text = "Edad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 104);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 1;
            label4.Text = "Teléfono:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 44);
            label3.Name = "label3";
            label3.Size = new Size(166, 25);
            label3.TabIndex = 0;
            label3.Text = "Nombre Completo:";
            // 
            // grpPlan
            // 
            grpPlan.BackColor = SystemColors.ButtonFace;
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Location = new Point(12, 362);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(225, 155);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Location = new Point(17, 113);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(102, 29);
            rbPremium.TabIndex = 6;
            rbPremium.TabStop = true;
            rbPremium.Text = "Premiun";
            rbPremium.UseVisualStyleBackColor = true;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Location = new Point(17, 78);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(105, 29);
            rbEstandar.TabIndex = 1;
            rbEstandar.TabStop = true;
            rbEstandar.Text = "Estandar";
            rbEstandar.UseVisualStyleBackColor = true;
            rbEstandar.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Location = new Point(17, 43);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(87, 29);
            rbBasico.TabIndex = 0;
            rbBasico.TabStop = true;
            rbBasico.Text = "Basico";
            rbBasico.UseVisualStyleBackColor = true;
            // 
            // grpServicios
            // 
            grpServicios.BackColor = SystemColors.ButtonFace;
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Location = new Point(359, 362);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(225, 155);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Location = new Point(6, 113);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(185, 29);
            chkSpinning.TabIndex = 6;
            chkSpinning.Text = "Clases de spinning";
            chkSpinning.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Location = new Point(6, 78);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(104, 29);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            chkCasillero.UseVisualStyleBackColor = true;
            chkCasillero.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Location = new Point(6, 43);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(196, 29);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador Personal";
            chkEntrenador.UseVisualStyleBackColor = true;
            chkEntrenador.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // grpPago
            // 
            grpPago.BackColor = SystemColors.ButtonFace;
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Location = new Point(677, 362);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(225, 155);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Location = new Point(17, 113);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(138, 29);
            rbTransferencia.TabIndex = 9;
            rbTransferencia.TabStop = true;
            rbTransferencia.Text = "Transferencia";
            rbTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Location = new Point(17, 78);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(87, 29);
            rbTarjeta.TabIndex = 8;
            rbTarjeta.TabStop = true;
            rbTarjeta.Text = "Tarjeta";
            rbTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Location = new Point(17, 43);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(99, 29);
            rbEfectivo.TabIndex = 7;
            rbEfectivo.TabStop = true;
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.UseVisualStyleBackColor = true;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(128, 64, 0);
            pnlBotones.BorderStyle = BorderStyle.Fixed3D;
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(1, 782);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(914, 137);
            pnlBotones.TabIndex = 5;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(701, 34);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(151, 49);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(371, 34);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(151, 49);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(42, 34);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(151, 49);
            btnCalcular.TabIndex = 6;
            btnCalcular.Text = "Cancelar";
            btnCalcular.UseVisualStyleBackColor = true;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = SystemColors.ButtonHighlight;
            pnlResumen.BorderStyle = BorderStyle.Fixed3D;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(label9);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(label8);
            pnlResumen.Controls.Add(label7);
            pnlResumen.Controls.Add(label6);
            pnlResumen.Location = new Point(12, 547);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(890, 197);
            pnlResumen.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(218, 157);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(69, 25);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "label11";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 157);
            label9.Name = "label9";
            label9.Size = new Size(118, 25);
            label9.TabIndex = 6;
            label9.Text = "Total a pagar:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(218, 106);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(69, 25);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "label11";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(218, 68);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(69, 25);
            lblDescuento.TabIndex = 4;
            lblDescuento.Text = "label10";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(218, 26);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(59, 25);
            lblSubtotal.TabIndex = 3;
            lblSubtotal.Text = "label9";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(17, 106);
            label8.Name = "label8";
            label8.Size = new Size(76, 25);
            label8.TabIndex = 2;
            label8.Text = "Recargo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(17, 68);
            label7.Name = "label7";
            label7.Size = new Size(96, 25);
            label7.TabIndex = 1;
            label7.Text = "Descuento";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 26);
            label6.Name = "label6";
            label6.Size = new Size(79, 25);
            label6.TabIndex = 0;
            label6.Text = "Subtotal";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmGym
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(914, 915);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Controls.Add(grpPago);
            Controls.Add(grpServicios);
            Controls.Add(grpPlan);
            Controls.Add(grpCliente);
            Controls.Add(pnlEncabezado);
            Name = "frmGym";
            Text = "FITZONA";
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
            pnlBotones.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label label2;
        private Label label1;
        private GroupBox grpCliente;
        private TextBox txtTelefono;
        private TextBox txtNombre;
        private Label label5;
        private Label label4;
        private Label label3;
        private GroupBox grpPlan;
        private GroupBox grpServicios;
        private GroupBox grpPago;
        private Panel pnlBotones;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
        private RadioButton rbEstandar;
        private RadioButton rbBasico;
        private RadioButton rbPremium;
        private CheckBox chkEntrenador;
        private RadioButton rbTransferencia;
        private RadioButton rbTarjeta;
        private RadioButton rbEfectivo;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;
        private Panel pnlResumen;
        private Label lblRecargo;
        private Label lblDescuento;
        private Label lblSubtotal;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label lblTotal;
        private Label label9;
        private NumericUpDown nudEdad;
        private ErrorProvider errorProvider1;
    }
}
