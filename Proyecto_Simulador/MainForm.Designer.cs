namespace SimuladorConsumo
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtPotencia = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtHorasUso = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDiasUso = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgvElectrodomesticos = new System.Windows.Forms.DataGridView();
            this.lblTotalKwh = new System.Windows.Forms.Label();
            this.lblTotalCosto = new System.Windows.Forms.Label();
            this.btnGuardarHistorial = new System.Windows.Forms.Button();
            this.btnVerHistorial = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvElectrodomesticos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nombre:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(145, 54);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(183, 23);
            this.txtNombre.TabIndex = 1;
            this.txtNombre.Validating += new System.ComponentModel.CancelEventHandler(this.txtNombre_Validating);
            // 
            // txtPotencia
            // 
            this.txtPotencia.Location = new System.Drawing.Point(145, 83);
            this.txtPotencia.Name = "txtPotencia";
            this.txtPotencia.Size = new System.Drawing.Size(183, 23);
            this.txtPotencia.TabIndex = 3;
            this.txtPotencia.Validating += new System.ComponentModel.CancelEventHandler(this.txtPotencia_Validating);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Potencia (Watts):";
            // 
            // txtHorasUso
            // 
            this.txtHorasUso.Location = new System.Drawing.Point(145, 112);
            this.txtHorasUso.Name = "txtHorasUso";
            this.txtHorasUso.Size = new System.Drawing.Size(183, 23);
            this.txtHorasUso.TabIndex = 5;
            this.txtHorasUso.Validating += new System.ComponentModel.CancelEventHandler(this.txtHorasUso_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Horas de Uso/Día:";
            // 
            // txtDiasUso
            // 
            this.txtDiasUso.Location = new System.Drawing.Point(145, 141);
            this.txtDiasUso.Name = "txtDiasUso";
            this.txtDiasUso.Size = new System.Drawing.Size(183, 23);
            this.txtDiasUso.TabIndex = 7;
            this.txtDiasUso.Validating += new System.ComponentModel.CancelEventHandler(this.txtDiasUso_Validating);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 15);
            this.label4.TabIndex = 6;
            this.label4.Text = "Días de Uso/Mes:";
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(21, 183);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(94, 28);
            this.btnNuevo.TabIndex = 8;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(121, 183);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(100, 28);
            this.btnGuardar.TabIndex = 9;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(227, 183);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(101, 28);
            this.btnEliminar.TabIndex = 10;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // dgvElectrodomesticos
            // 
            this.dgvElectrodomesticos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvElectrodomesticos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvElectrodomesticos.Location = new System.Drawing.Point(350, 54);
            this.dgvElectrodomesticos.Name = "dgvElectrodomesticos";
            this.dgvElectrodomesticos.RowTemplate.Height = 25;
            this.dgvElectrodomesticos.Size = new System.Drawing.Size(564, 273);
            this.dgvElectrodomesticos.TabIndex = 11;
            this.dgvElectrodomesticos.SelectionChanged += new System.EventHandler(this.dgvElectrodomesticos_SelectionChanged);
            // 
            // lblTotalKwh
            // 
            this.lblTotalKwh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalKwh.AutoSize = true;
            this.lblTotalKwh.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalKwh.Location = new System.Drawing.Point(346, 351);
            this.lblTotalKwh.Name = "lblTotalKwh";
            this.lblTotalKwh.Size = new System.Drawing.Size(188, 21);
            this.lblTotalKwh.TabIndex = 12;
            this.lblTotalKwh.Text = "Consumo Total: 0 Kwh";
            // 
            // lblTotalCosto
            // 
            this.lblTotalCosto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCosto.AutoSize = true;
            this.lblTotalCosto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTotalCosto.Location = new System.Drawing.Point(346, 379);
            this.lblTotalCosto.Name = "lblTotalCosto";
            this.lblTotalCosto.Size = new System.Drawing.Size(186, 21);
            this.lblTotalCosto.TabIndex = 13;
            this.lblTotalCosto.Text = "Costo Estimado: $0.00";
            // 
            // btnGuardarHistorial
            // 
            this.btnGuardarHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarHistorial.Location = new System.Drawing.Point(747, 340);
            this.btnGuardarHistorial.Name = "btnGuardarHistorial";
            this.btnGuardarHistorial.Size = new System.Drawing.Size(167, 28);
            this.btnGuardarHistorial.TabIndex = 14;
            this.btnGuardarHistorial.Text = "Guardar Cálculo en Historial";
            this.btnGuardarHistorial.UseVisualStyleBackColor = true;
            this.btnGuardarHistorial.Click += new System.EventHandler(this.btnGuardarHistorial_Click);
            // 
            // btnVerHistorial
            // 
            this.btnVerHistorial.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerHistorial.Location = new System.Drawing.Point(747, 374);
            this.btnVerHistorial.Name = "btnVerHistorial";
            this.btnVerHistorial.Size = new System.Drawing.Size(167, 28);
            this.btnVerHistorial.TabIndex = 15;
            this.btnVerHistorial.Text = "Ver Historial";
            this.btnVerHistorial.UseVisualStyleBackColor = true;
            this.btnVerHistorial.Click += new System.EventHandler(this.btnVerHistorial_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(21, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(193, 21);
            this.label5.TabIndex = 16;
            this.label5.Text = "Registrar Electrodoméstico";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label6.Location = new System.Drawing.Point(350, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(155, 21);
            this.label6.TabIndex = 17;
            this.label6.Text = "Mis Electrodomésticos";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(937, 423);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnVerHistorial);
            this.Controls.Add(this.btnGuardarHistorial);
            this.Controls.Add(this.lblTotalCosto);
            this.Controls.Add(this.lblTotalKwh);
            this.Controls.Add(this.dgvElectrodomesticos);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.txtDiasUso);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtHorasUso);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtPotencia);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.label1);
            this.MinimumSize = new System.Drawing.Size(850, 450);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simulador de Consumo";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvElectrodomesticos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtPotencia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtHorasUso;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDiasUso;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvElectrodomesticos;
        private System.Windows.Forms.Label lblTotalKwh;
        private System.Windows.Forms.Label lblTotalCosto;
        private System.Windows.Forms.Button btnGuardarHistorial;
        private System.Windows.Forms.Button btnVerHistorial;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}