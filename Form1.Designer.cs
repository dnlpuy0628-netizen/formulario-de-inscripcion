namespace practica_GYM
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.numudEdad = new System.Windows.Forms.NumericUpDown();
            this.grpPlan = new System.Windows.Forms.GroupBox();
            this.grpServicio = new System.Windows.Forms.GroupBox();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.pnlResultado = new System.Windows.Forms.Panel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.rbtnBasico = new System.Windows.Forms.RadioButton();
            this.rbtnEstandar = new System.Windows.Forms.RadioButton();
            this.rbtnPremiun = new System.Windows.Forms.RadioButton();
            this.rbtnTransferencia = new System.Windows.Forms.RadioButton();
            this.rbtnTarjeta = new System.Windows.Forms.RadioButton();
            this.rbtnEfectivo = new System.Windows.Forms.RadioButton();
            this.chkEntrenador = new System.Windows.Forms.CheckBox();
            this.chkCasillero = new System.Windows.Forms.CheckBox();
            this.chkSpinning = new System.Windows.Forms.CheckBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.errorProviderNombre = new System.Windows.Forms.ErrorProvider(this.components);
            this.errorProviderTelefono = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numudEdad)).BeginInit();
            this.grpPlan.SuspendLayout();
            this.grpServicio.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.pnlResultado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderNombre)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderTelefono)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(932, 64);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(268, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Formulario de inscripcio mensual";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(269, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(295, 32);
            this.label2.TabIndex = 1;
            this.label2.Text = "GIMNASIO FITZONA";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // grpCliente
            // 
            this.grpCliente.Controls.Add(this.numudEdad);
            this.grpCliente.Controls.Add(this.label5);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.label4);
            this.grpCliente.Controls.Add(this.label3);
            this.grpCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCliente.Location = new System.Drawing.Point(12, 70);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(792, 148);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del cliente";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(17, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 25);
            this.label3.TabIndex = 0;
            this.label3.Text = "Nombre";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(17, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Telefono";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(112, 26);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(645, 27);
            this.txtNombre.TabIndex = 2;
            this.txtNombre.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            this.txtNombre.Validating += new System.ComponentModel.CancelEventHandler(this.txtNombre_Validating);
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(112, 81);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(227, 27);
            this.txtTelefono.TabIndex = 3;
            this.txtTelefono.TextChanged += new System.EventHandler(this.txtNumero_TextChanged);
            this.txtTelefono.Validating += new System.ComponentModel.CancelEventHandler(this.txtTelefono_Validating);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(446, 83);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Edad";
            // 
            // numudEdad
            // 
            this.numudEdad.Location = new System.Drawing.Point(510, 83);
            this.numudEdad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numudEdad.Name = "numudEdad";
            this.numudEdad.Size = new System.Drawing.Size(85, 27);
            this.numudEdad.TabIndex = 5;
            this.numudEdad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpPlan
            // 
            this.grpPlan.Controls.Add(this.rbtnPremiun);
            this.grpPlan.Controls.Add(this.rbtnEstandar);
            this.grpPlan.Controls.Add(this.rbtnBasico);
            this.grpPlan.Location = new System.Drawing.Point(30, 258);
            this.grpPlan.Name = "grpPlan";
            this.grpPlan.Size = new System.Drawing.Size(274, 157);
            this.grpPlan.TabIndex = 2;
            this.grpPlan.TabStop = false;
            this.grpPlan.Text = "Plan";
            // 
            // grpServicio
            // 
            this.grpServicio.Controls.Add(this.chkSpinning);
            this.grpServicio.Controls.Add(this.chkCasillero);
            this.grpServicio.Controls.Add(this.chkEntrenador);
            this.grpServicio.Location = new System.Drawing.Point(333, 258);
            this.grpServicio.Name = "grpServicio";
            this.grpServicio.Size = new System.Drawing.Size(274, 157);
            this.grpServicio.TabIndex = 3;
            this.grpServicio.TabStop = false;
            this.grpServicio.Text = "Servicio";
            // 
            // grpPago
            // 
            this.grpPago.Controls.Add(this.rbtnTransferencia);
            this.grpPago.Controls.Add(this.rbtnTarjeta);
            this.grpPago.Controls.Add(this.rbtnEfectivo);
            this.grpPago.Location = new System.Drawing.Point(646, 258);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(274, 157);
            this.grpPago.TabIndex = 3;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Pago";
            // 
            // pnlBotones
            // 
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 630);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(932, 50);
            this.pnlBotones.TabIndex = 4;
            // 
            // pnlResultado
            // 
            this.pnlResultado.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlResultado.Controls.Add(this.lblTotal);
            this.pnlResultado.Controls.Add(this.label9);
            this.pnlResultado.Controls.Add(this.lblDescuento);
            this.pnlResultado.Controls.Add(this.lblRecargo);
            this.pnlResultado.Controls.Add(this.lblSubtotal);
            this.pnlResultado.Controls.Add(this.label8);
            this.pnlResultado.Controls.Add(this.label7);
            this.pnlResultado.Controls.Add(this.label6);
            this.pnlResultado.Location = new System.Drawing.Point(0, 457);
            this.pnlResultado.Name = "pnlResultado";
            this.pnlResultado.Size = new System.Drawing.Size(932, 148);
            this.pnlResultado.TabIndex = 5;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(34, 9);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(176, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(378, 9);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(176, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(691, 9);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(176, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(37, 16);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 25);
            this.label6.TabIndex = 6;
            this.label6.Text = "Subtotal:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(37, 100);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 25);
            this.label7.TabIndex = 7;
            this.label7.Text = "Recargo:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(37, 59);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 25);
            this.label8.TabIndex = 8;
            this.label8.Text = "Descuento:";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // rbtnBasico
            // 
            this.rbtnBasico.AutoSize = true;
            this.rbtnBasico.Location = new System.Drawing.Point(24, 40);
            this.rbtnBasico.Name = "rbtnBasico";
            this.rbtnBasico.Size = new System.Drawing.Size(70, 20);
            this.rbtnBasico.TabIndex = 0;
            this.rbtnBasico.TabStop = true;
            this.rbtnBasico.Text = "Basico";
            this.rbtnBasico.UseVisualStyleBackColor = true;
            this.rbtnBasico.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rbtnEstandar
            // 
            this.rbtnEstandar.AutoSize = true;
            this.rbtnEstandar.Location = new System.Drawing.Point(24, 66);
            this.rbtnEstandar.Name = "rbtnEstandar";
            this.rbtnEstandar.Size = new System.Drawing.Size(82, 20);
            this.rbtnEstandar.TabIndex = 1;
            this.rbtnEstandar.TabStop = true;
            this.rbtnEstandar.Text = "Estandar";
            this.rbtnEstandar.UseVisualStyleBackColor = true;
            // 
            // rbtnPremiun
            // 
            this.rbtnPremiun.AutoSize = true;
            this.rbtnPremiun.Location = new System.Drawing.Point(24, 92);
            this.rbtnPremiun.Name = "rbtnPremiun";
            this.rbtnPremiun.Size = new System.Drawing.Size(77, 20);
            this.rbtnPremiun.TabIndex = 2;
            this.rbtnPremiun.TabStop = true;
            this.rbtnPremiun.Text = "Premiun";
            this.rbtnPremiun.UseVisualStyleBackColor = true;
            // 
            // rbtnTransferencia
            // 
            this.rbtnTransferencia.AutoSize = true;
            this.rbtnTransferencia.Location = new System.Drawing.Point(21, 92);
            this.rbtnTransferencia.Name = "rbtnTransferencia";
            this.rbtnTransferencia.Size = new System.Drawing.Size(111, 20);
            this.rbtnTransferencia.TabIndex = 5;
            this.rbtnTransferencia.TabStop = true;
            this.rbtnTransferencia.Text = "Transferencia";
            this.rbtnTransferencia.UseVisualStyleBackColor = true;
            // 
            // rbtnTarjeta
            // 
            this.rbtnTarjeta.AutoSize = true;
            this.rbtnTarjeta.Location = new System.Drawing.Point(21, 66);
            this.rbtnTarjeta.Name = "rbtnTarjeta";
            this.rbtnTarjeta.Size = new System.Drawing.Size(71, 20);
            this.rbtnTarjeta.TabIndex = 4;
            this.rbtnTarjeta.TabStop = true;
            this.rbtnTarjeta.Text = "Tarjeta";
            this.rbtnTarjeta.UseVisualStyleBackColor = true;
            // 
            // rbtnEfectivo
            // 
            this.rbtnEfectivo.AutoSize = true;
            this.rbtnEfectivo.Location = new System.Drawing.Point(21, 40);
            this.rbtnEfectivo.Name = "rbtnEfectivo";
            this.rbtnEfectivo.Size = new System.Drawing.Size(76, 20);
            this.rbtnEfectivo.TabIndex = 3;
            this.rbtnEfectivo.TabStop = true;
            this.rbtnEfectivo.Text = "Efectivo";
            this.rbtnEfectivo.UseVisualStyleBackColor = true;
            // 
            // chkEntrenador
            // 
            this.chkEntrenador.AutoSize = true;
            this.chkEntrenador.Location = new System.Drawing.Point(37, 40);
            this.chkEntrenador.Name = "chkEntrenador";
            this.chkEntrenador.Size = new System.Drawing.Size(152, 20);
            this.chkEntrenador.TabIndex = 0;
            this.chkEntrenador.Text = "Entrenador Personal";
            this.chkEntrenador.UseVisualStyleBackColor = true;
            // 
            // chkCasillero
            // 
            this.chkCasillero.AutoSize = true;
            this.chkCasillero.Location = new System.Drawing.Point(37, 67);
            this.chkCasillero.Name = "chkCasillero";
            this.chkCasillero.Size = new System.Drawing.Size(82, 20);
            this.chkCasillero.TabIndex = 1;
            this.chkCasillero.Text = "Casillero";
            this.chkCasillero.UseVisualStyleBackColor = true;
            // 
            // chkSpinning
            // 
            this.chkSpinning.AutoSize = true;
            this.chkSpinning.Location = new System.Drawing.Point(37, 93);
            this.chkSpinning.Name = "chkSpinning";
            this.chkSpinning.Size = new System.Drawing.Size(138, 20);
            this.chkSpinning.TabIndex = 2;
            this.chkSpinning.Text = "Clase de Spinning";
            this.chkSpinning.UseVisualStyleBackColor = true;
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Location = new System.Drawing.Point(155, 59);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(23, 25);
            this.lblDescuento.TabIndex = 11;
            this.lblDescuento.Text = "0";
            // 
            // lblRecargo
            // 
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecargo.Location = new System.Drawing.Point(155, 100);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(23, 25);
            this.lblRecargo.TabIndex = 10;
            this.lblRecargo.Text = "0";
            this.lblRecargo.Click += new System.EventHandler(this.label10_Click);
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Location = new System.Drawing.Point(155, 16);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(23, 25);
            this.lblSubtotal.TabIndex = 9;
            this.lblSubtotal.Text = "0";
            this.lblSubtotal.Click += new System.EventHandler(this.lblSubtotal_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(350, 10);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(259, 32);
            this.label9.TabIndex = 2;
            this.label9.Text = "TOTAL A PAGAR:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(640, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(31, 32);
            this.lblTotal.TabIndex = 12;
            this.lblTotal.Text = "0";
            this.lblTotal.Click += new System.EventHandler(this.label10_Click_1);
            // 
            // errorProviderNombre
            // 
            this.errorProviderNombre.ContainerControl = this;
            // 
            // errorProviderTelefono
            // 
            this.errorProviderTelefono.ContainerControl = this;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 680);
            this.Controls.Add(this.pnlResultado);
            this.Controls.Add(this.pnlBotones);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpServicio);
            this.Controls.Add(this.grpPlan);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numudEdad)).EndInit();
            this.grpPlan.ResumeLayout(false);
            this.grpPlan.PerformLayout();
            this.grpServicio.ResumeLayout(false);
            this.grpServicio.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlResultado.ResumeLayout(false);
            this.pnlResultado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderNombre)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderTelefono)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numudEdad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.GroupBox grpServicio;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Panel pnlResultado;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rbtnPremiun;
        private System.Windows.Forms.RadioButton rbtnEstandar;
        private System.Windows.Forms.RadioButton rbtnBasico;
        private System.Windows.Forms.CheckBox chkSpinning;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.RadioButton rbtnTransferencia;
        private System.Windows.Forms.RadioButton rbtnTarjeta;
        private System.Windows.Forms.RadioButton rbtnEfectivo;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ErrorProvider errorProviderNombre;
        private System.Windows.Forms.ErrorProvider errorProviderTelefono;
    }
}

