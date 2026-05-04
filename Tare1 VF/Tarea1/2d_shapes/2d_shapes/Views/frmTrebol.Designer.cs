namespace _2d_shapes.Views
{
    partial class frmTrebol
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
            this.lblGrafico = new System.Windows.Forms.Label();
            this.lblArea_Trebol = new System.Windows.Forms.Label();
            this.lblPerimetro_Trebol = new System.Windows.Forms.Label();
            this.lblArea_Info = new System.Windows.Forms.Label();
            this.lblPerimetro_Info = new System.Windows.Forms.Label();
            this.lblSalidas = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnResetear = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblProceso = new System.Windows.Forms.Label();
            this.txtRadio_Trebol = new System.Windows.Forms.TextBox();
            this.lblAncho = new System.Windows.Forms.Label();
            this.lblEntrada = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblGrafico
            // 
            this.lblGrafico.AutoSize = true;
            this.lblGrafico.Location = new System.Drawing.Point(348, 27);
            this.lblGrafico.Name = "lblGrafico";
            this.lblGrafico.Size = new System.Drawing.Size(41, 13);
            this.lblGrafico.TabIndex = 29;
            this.lblGrafico.Text = "Grafico";
            this.lblGrafico.Click += new System.EventHandler(this.lblGrafico_Click);
            // 
            // lblArea_Trebol
            // 
            this.lblArea_Trebol.AutoSize = true;
            this.lblArea_Trebol.Location = new System.Drawing.Point(100, 306);
            this.lblArea_Trebol.Name = "lblArea_Trebol";
            this.lblArea_Trebol.Size = new System.Drawing.Size(0, 13);
            this.lblArea_Trebol.TabIndex = 28;
            // 
            // lblPerimetro_Trebol
            // 
            this.lblPerimetro_Trebol.AutoSize = true;
            this.lblPerimetro_Trebol.Location = new System.Drawing.Point(100, 276);
            this.lblPerimetro_Trebol.Name = "lblPerimetro_Trebol";
            this.lblPerimetro_Trebol.Size = new System.Drawing.Size(0, 13);
            this.lblPerimetro_Trebol.TabIndex = 27;
            // 
            // lblArea_Info
            // 
            this.lblArea_Info.AutoSize = true;
            this.lblArea_Info.Location = new System.Drawing.Point(26, 306);
            this.lblArea_Info.Name = "lblArea_Info";
            this.lblArea_Info.Size = new System.Drawing.Size(35, 13);
            this.lblArea_Info.TabIndex = 26;
            this.lblArea_Info.Text = "Área :";
            // 
            // lblPerimetro_Info
            // 
            this.lblPerimetro_Info.AutoSize = true;
            this.lblPerimetro_Info.Location = new System.Drawing.Point(26, 276);
            this.lblPerimetro_Info.Name = "lblPerimetro_Info";
            this.lblPerimetro_Info.Size = new System.Drawing.Size(57, 13);
            this.lblPerimetro_Info.TabIndex = 25;
            this.lblPerimetro_Info.Text = "Perimetro :";
            // 
            // lblSalidas
            // 
            this.lblSalidas.AutoSize = true;
            this.lblSalidas.Location = new System.Drawing.Point(29, 233);
            this.lblSalidas.Name = "lblSalidas";
            this.lblSalidas.Size = new System.Drawing.Size(41, 13);
            this.lblSalidas.TabIndex = 24;
            this.lblSalidas.Text = "Salidas";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(225, 178);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(75, 23);
            this.btnSalir.TabIndex = 23;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnResetear
            // 
            this.btnResetear.Location = new System.Drawing.Point(125, 179);
            this.btnResetear.Name = "btnResetear";
            this.btnResetear.Size = new System.Drawing.Size(75, 23);
            this.btnResetear.TabIndex = 22;
            this.btnResetear.Text = "Resetear";
            this.btnResetear.UseVisualStyleBackColor = true;
            this.btnResetear.Click += new System.EventHandler(this.btnResetear_Click);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(26, 179);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(75, 23);
            this.btnCalcular.TabIndex = 21;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblProceso
            // 
            this.lblProceso.AutoSize = true;
            this.lblProceso.Location = new System.Drawing.Point(26, 149);
            this.lblProceso.Name = "lblProceso";
            this.lblProceso.Size = new System.Drawing.Size(46, 13);
            this.lblProceso.TabIndex = 20;
            this.lblProceso.Text = "Proceso";
            // 
            // txtRadio_Trebol
            // 
            this.txtRadio_Trebol.Location = new System.Drawing.Point(103, 87);
            this.txtRadio_Trebol.Name = "txtRadio_Trebol";
            this.txtRadio_Trebol.Size = new System.Drawing.Size(100, 20);
            this.txtRadio_Trebol.TabIndex = 18;
            // 
            // lblAncho
            // 
            this.lblAncho.AutoSize = true;
            this.lblAncho.Location = new System.Drawing.Point(29, 95);
            this.lblAncho.Name = "lblAncho";
            this.lblAncho.Size = new System.Drawing.Size(38, 13);
            this.lblAncho.TabIndex = 16;
            this.lblAncho.Text = "Radio:";
            this.lblAncho.Click += new System.EventHandler(this.lblAncho_Click);
            // 
            // lblEntrada
            // 
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.Location = new System.Drawing.Point(23, 27);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Size = new System.Drawing.Size(52, 13);
            this.lblEntrada.TabIndex = 15;
            this.lblEntrada.Text = "Entradas:";
            // 
            // frmTrebol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblGrafico);
            this.Controls.Add(this.lblArea_Trebol);
            this.Controls.Add(this.lblPerimetro_Trebol);
            this.Controls.Add(this.lblArea_Info);
            this.Controls.Add(this.lblPerimetro_Info);
            this.Controls.Add(this.lblSalidas);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnResetear);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lblProceso);
            this.Controls.Add(this.txtRadio_Trebol);
            this.Controls.Add(this.lblAncho);
            this.Controls.Add(this.lblEntrada);
            this.Name = "frmTrebol";
            this.Text = "frmTrebol";
            this.Load += new System.EventHandler(this.frmTrebol_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmTrebol_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblGrafico;
        private System.Windows.Forms.Label lblArea_Trebol;
        private System.Windows.Forms.Label lblPerimetro_Trebol;
        private System.Windows.Forms.Label lblArea_Info;
        private System.Windows.Forms.Label lblPerimetro_Info;
        private System.Windows.Forms.Label lblSalidas;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnResetear;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblProceso;
        private System.Windows.Forms.TextBox txtRadio_Trebol;
        private System.Windows.Forms.Label lblAncho;
        private System.Windows.Forms.Label lblEntrada;
    }
}