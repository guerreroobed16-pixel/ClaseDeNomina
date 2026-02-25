namespace ClaseDeNomina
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
            this.lblSueldoBruto = new System.Windows.Forms.Label();
            this.lblAfp = new System.Windows.Forms.Label();
            this.lblArs = new System.Windows.Forms.Label();
            this.lblIsr = new System.Windows.Forms.Label();
            this.lblSueldoNeto = new System.Windows.Forms.Label();
            this.lblTotalDesc = new System.Windows.Forms.Label();
            this.txtSueldoBruto = new System.Windows.Forms.TextBox();
            this.txtAfp = new System.Windows.Forms.TextBox();
            this.txtArs = new System.Windows.Forms.TextBox();
            this.txtIsr = new System.Windows.Forms.TextBox();
            this.txtTotalDesc = new System.Windows.Forms.TextBox();
            this.txtSueldoNeto = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblSueldoBruto
            // 
            this.lblSueldoBruto.AutoSize = true;
            this.lblSueldoBruto.Location = new System.Drawing.Point(180, 235);
            this.lblSueldoBruto.Name = "lblSueldoBruto";
            this.lblSueldoBruto.Size = new System.Drawing.Size(84, 16);
            this.lblSueldoBruto.TabIndex = 0;
            this.lblSueldoBruto.Text = "Sueldo Bruto";
            // 
            // lblAfp
            // 
            this.lblAfp.AutoSize = true;
            this.lblAfp.Location = new System.Drawing.Point(29, 89);
            this.lblAfp.Name = "lblAfp";
            this.lblAfp.Size = new System.Drawing.Size(33, 16);
            this.lblAfp.TabIndex = 1;
            this.lblAfp.Text = "AFP";
            // 
            // lblArs
            // 
            this.lblArs.AutoSize = true;
            this.lblArs.Location = new System.Drawing.Point(29, 158);
            this.lblArs.Name = "lblArs";
            this.lblArs.Size = new System.Drawing.Size(35, 16);
            this.lblArs.TabIndex = 2;
            this.lblArs.Text = "ARS";
            // 
            // lblIsr
            // 
            this.lblIsr.AutoSize = true;
            this.lblIsr.Location = new System.Drawing.Point(29, 235);
            this.lblIsr.Name = "lblIsr";
            this.lblIsr.Size = new System.Drawing.Size(29, 16);
            this.lblIsr.TabIndex = 3;
            this.lblIsr.Text = "ISR";
            // 
            // lblSueldoNeto
            // 
            this.lblSueldoNeto.AutoSize = true;
            this.lblSueldoNeto.Location = new System.Drawing.Point(180, 158);
            this.lblSueldoNeto.Name = "lblSueldoNeto";
            this.lblSueldoNeto.Size = new System.Drawing.Size(82, 16);
            this.lblSueldoNeto.TabIndex = 4;
            this.lblSueldoNeto.Text = "Sueldo Neto";
            // 
            // lblTotalDesc
            // 
            this.lblTotalDesc.AutoSize = true;
            this.lblTotalDesc.Location = new System.Drawing.Point(180, 89);
            this.lblTotalDesc.Name = "lblTotalDesc";
            this.lblTotalDesc.Size = new System.Drawing.Size(106, 16);
            this.lblTotalDesc.TabIndex = 5;
            this.lblTotalDesc.Text = "Total Descuento";
            // 
            // txtSueldoBruto
            // 
            this.txtSueldoBruto.Location = new System.Drawing.Point(183, 177);
            this.txtSueldoBruto.Multiline = true;
            this.txtSueldoBruto.Name = "txtSueldoBruto";
            this.txtSueldoBruto.Size = new System.Drawing.Size(100, 22);
            this.txtSueldoBruto.TabIndex = 6;
            // 
            // txtAfp
            // 
            this.txtAfp.Location = new System.Drawing.Point(32, 108);
            this.txtAfp.Name = "txtAfp";
            this.txtAfp.ReadOnly = true;
            this.txtAfp.Size = new System.Drawing.Size(100, 22);
            this.txtAfp.TabIndex = 7;
            // 
            // txtArs
            // 
            this.txtArs.Location = new System.Drawing.Point(32, 177);
            this.txtArs.Name = "txtArs";
            this.txtArs.ReadOnly = true;
            this.txtArs.Size = new System.Drawing.Size(100, 22);
            this.txtArs.TabIndex = 8;
            // 
            // txtIsr
            // 
            this.txtIsr.Location = new System.Drawing.Point(32, 254);
            this.txtIsr.Name = "txtIsr";
            this.txtIsr.ReadOnly = true;
            this.txtIsr.Size = new System.Drawing.Size(100, 22);
            this.txtIsr.TabIndex = 9;
            // 
            // txtTotalDesc
            // 
            this.txtTotalDesc.Location = new System.Drawing.Point(183, 108);
            this.txtTotalDesc.Name = "txtTotalDesc";
            this.txtTotalDesc.ReadOnly = true;
            this.txtTotalDesc.Size = new System.Drawing.Size(100, 22);
            this.txtTotalDesc.TabIndex = 10;
            // 
            // txtSueldoNeto
            // 
            this.txtSueldoNeto.Location = new System.Drawing.Point(183, 254);
            this.txtSueldoNeto.Name = "txtSueldoNeto";
            this.txtSueldoNeto.ReadOnly = true;
            this.txtSueldoNeto.Size = new System.Drawing.Size(100, 22);
            this.txtSueldoNeto.TabIndex = 11;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(95, 312);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(146, 47);
            this.btnCalcular.TabIndex = 12;
            this.btnCalcular.Text = "Calcular Nomina";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(132, 365);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(75, 37);
            this.btnLimpiar.TabIndex = 13;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txtSueldoNeto);
            this.Controls.Add(this.txtTotalDesc);
            this.Controls.Add(this.txtIsr);
            this.Controls.Add(this.txtArs);
            this.Controls.Add(this.txtAfp);
            this.Controls.Add(this.txtSueldoBruto);
            this.Controls.Add(this.lblTotalDesc);
            this.Controls.Add(this.lblSueldoNeto);
            this.Controls.Add(this.lblIsr);
            this.Controls.Add(this.lblArs);
            this.Controls.Add(this.lblAfp);
            this.Controls.Add(this.lblSueldoBruto);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSueldoBruto;
        private System.Windows.Forms.Label lblAfp;
        private System.Windows.Forms.Label lblArs;
        private System.Windows.Forms.Label lblIsr;
        private System.Windows.Forms.Label lblSueldoNeto;
        private System.Windows.Forms.Label lblTotalDesc;
        private System.Windows.Forms.TextBox txtSueldoBruto;
        private System.Windows.Forms.TextBox txtAfp;
        private System.Windows.Forms.TextBox txtArs;
        private System.Windows.Forms.TextBox txtIsr;
        private System.Windows.Forms.TextBox txtTotalDesc;
        private System.Windows.Forms.TextBox txtSueldoNeto;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
    }
}

