namespace frmReservas
{
    partial class Form1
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
            txtHuesped = new TextBox();
            txtHabitacion = new TextBox();
            txtTelefono = new TextBox();
            txtNoches = new TextBox();
            btnRegistrar = new Button();
            btnReserva = new Button();
            btnSalir = new Button();
            cboTipo = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblImporte = new Label();
            lblReservas = new Label();
            lblItbis = new Label();
            lblTotal = new Label();
            lblIngresos = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(143, 33);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(315, 31);
            txtHuesped.TabIndex = 0;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(173, 104);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(87, 31);
            txtHabitacion.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(599, 33);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(207, 31);
            txtTelefono.TabIndex = 3;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(719, 104);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(87, 31);
            txtNoches.TabIndex = 4;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(112, 350);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(132, 56);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnReserva
            // 
            btnReserva.Location = new Point(352, 350);
            btnReserva.Name = "btnReserva";
            btnReserva.Size = new Size(132, 56);
            btnReserva.TabIndex = 6;
            btnReserva.Text = "Nueva reserva";
            btnReserva.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(599, 350);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(132, 56);
            btnSalir.TabIndex = 7;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(394, 104);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(182, 33);
            cboTipo.TabIndex = 8;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 36);
            label1.Name = "label1";
            label1.Size = new Size(83, 25);
            label1.TabIndex = 9;
            label1.Text = "Huesped";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 112);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 10;
            label2.Text = "Habitacion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(323, 112);
            label3.Name = "label3";
            label3.Size = new Size(47, 25);
            label3.TabIndex = 11;
            label3.Text = "Tipo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(630, 110);
            label4.Name = "label4";
            label4.Size = new Size(71, 25);
            label4.TabIndex = 12;
            label4.Text = "Noches";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(510, 39);
            label5.Name = "label5";
            label5.Size = new Size(79, 25);
            label5.TabIndex = 13;
            label5.Text = "Telefono";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(42, 216);
            label6.Name = "label6";
            label6.Size = new Size(101, 30);
            label6.TabIndex = 14;
            label6.Text = "Importe";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Black", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(42, 273);
            label7.Name = "label7";
            label7.Size = new Size(109, 30);
            label7.TabIndex = 15;
            label7.Text = "Reservas";
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Location = new Point(168, 216);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(76, 25);
            lblImporte.TabIndex = 16;
            lblImporte.Text = "Importe";
            // 
            // lblReservas
            // 
            lblReservas.AutoSize = true;
            lblReservas.Location = new Point(173, 273);
            lblReservas.Name = "lblReservas";
            lblReservas.Size = new Size(76, 25);
            lblReservas.TabIndex = 17;
            lblReservas.Text = "Importe";
            // 
            // lblItbis
            // 
            lblItbis.AutoSize = true;
            lblItbis.Location = new Point(323, 216);
            lblItbis.Name = "lblItbis";
            lblItbis.Size = new Size(76, 25);
            lblItbis.TabIndex = 18;
            lblItbis.Text = "Importe";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(513, 216);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(76, 25);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "Importe";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Location = new Point(355, 273);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(76, 25);
            lblIngresos.TabIndex = 20;
            lblIngresos.Text = "Importe";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(431, 216);
            label8.Name = "label8";
            label8.Size = new Size(64, 25);
            label8.TabIndex = 21;
            label8.Text = "Total:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(255, 216);
            label9.Name = "label9";
            label9.Size = new Size(59, 25);
            label9.TabIndex = 22;
            label9.Text = "Itbis:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(255, 273);
            label10.Name = "label10";
            label10.Size = new Size(94, 25);
            label10.TabIndex = 23;
            label10.Text = "Ingresos:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(851, 480);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lblIngresos);
            Controls.Add(lblTotal);
            Controls.Add(lblItbis);
            Controls.Add(lblReservas);
            Controls.Add(lblImporte);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cboTipo);
            Controls.Add(btnSalir);
            Controls.Add(btnReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(txtNoches);
            Controls.Add(txtTelefono);
            Controls.Add(txtHabitacion);
            Controls.Add(txtHuesped);
            Name = "Form1";
            Text = "Reservas de brisas del Este";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtHuesped;
        private TextBox txtHabitacion;
        private TextBox txtTelefono;
        private TextBox txtNoches;
        private Button btnRegistrar;
        private Button btnReserva;
        private Button btnSalir;
        private ComboBox cboTipo;
        private ErrorProvider errorProvider1;
        private Label lblImporte;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblReservas;
        private Label lblTotal;
        private Label lblItbis;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label lblIngresos;
    }
}
