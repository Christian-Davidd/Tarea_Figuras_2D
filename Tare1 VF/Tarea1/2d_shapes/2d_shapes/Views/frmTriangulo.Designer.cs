namespace _2d_shapes.Views
{
    partial class frmTriangulo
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
            this.lblEntrada_Tringlo = new System.Windows.Forms.Label();
            this.lblLado1_triangulo = new System.Windows.Forms.Label();
            this.lblLado2_triangulo = new System.Windows.Forms.Label();
            this.lblLado3_triangulo = new System.Windows.Forms.Label();
            this.btnCacular_Tri = new System.Windows.Forms.Button();
            this.btnResetear_Tri = new System.Windows.Forms.Button();
            this.btnSalir_Tri = new System.Windows.Forms.Button();
            this.lblResultadosInfo_Tri = new System.Windows.Forms.Label();
            this.lblAreaInfo_Tri = new System.Windows.Forms.Label();
            this.lblPerimetroInfo_Tri = new System.Windows.Forms.Label();
            this.lblGrafico_Tri = new System.Windows.Forms.Label();
            this.txtLado1_Tri = new System.Windows.Forms.TextBox();
            this.txtLado2_Tri = new System.Windows.Forms.TextBox();
            this.txtLado3_Tri = new System.Windows.Forms.TextBox();
            this.lblArea_Tri = new System.Windows.Forms.Label();
            this.lblPerimetro_Tri = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblEntrada_Tringlo
            // 
            this.lblEntrada_Tringlo.AutoSize = true;
            this.lblEntrada_Tringlo.Location = new System.Drawing.Point(25, 36);
            this.lblEntrada_Tringlo.Name = "lblEntrada_Tringlo";
            this.lblEntrada_Tringlo.Size = new System.Drawing.Size(47, 13);
            this.lblEntrada_Tringlo.TabIndex = 0;
            this.lblEntrada_Tringlo.Text = "Entrada:";
            this.lblEntrada_Tringlo.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblLado1_triangulo
            // 
            this.lblLado1_triangulo.AutoSize = true;
            this.lblLado1_triangulo.Location = new System.Drawing.Point(28, 78);
            this.lblLado1_triangulo.Name = "lblLado1_triangulo";
            this.lblLado1_triangulo.Size = new System.Drawing.Size(43, 13);
            this.lblLado1_triangulo.TabIndex = 1;
            this.lblLado1_triangulo.Text = "Lado 1:";
            // 
            // lblLado2_triangulo
            // 
            this.lblLado2_triangulo.AutoSize = true;
            this.lblLado2_triangulo.Location = new System.Drawing.Point(28, 112);
            this.lblLado2_triangulo.Name = "lblLado2_triangulo";
            this.lblLado2_triangulo.Size = new System.Drawing.Size(43, 13);
            this.lblLado2_triangulo.TabIndex = 2;
            this.lblLado2_triangulo.Text = "Lado 2:";
            // 
            // lblLado3_triangulo
            // 
            this.lblLado3_triangulo.AutoSize = true;
            this.lblLado3_triangulo.Location = new System.Drawing.Point(28, 151);
            this.lblLado3_triangulo.Name = "lblLado3_triangulo";
            this.lblLado3_triangulo.Size = new System.Drawing.Size(43, 13);
            this.lblLado3_triangulo.TabIndex = 3;
            this.lblLado3_triangulo.Text = "Lado 3:";
            // 
            // btnCacular_Tri
            // 
            this.btnCacular_Tri.Location = new System.Drawing.Point(28, 187);
            this.btnCacular_Tri.Name = "btnCacular_Tri";
            this.btnCacular_Tri.Size = new System.Drawing.Size(75, 23);
            this.btnCacular_Tri.TabIndex = 4;
            this.btnCacular_Tri.Text = "Calcular";
            this.btnCacular_Tri.UseVisualStyleBackColor = true;
            this.btnCacular_Tri.Click += new System.EventHandler(this.btnCacular_Tri_Click);
            // 
            // btnResetear_Tri
            // 
            this.btnResetear_Tri.Location = new System.Drawing.Point(142, 187);
            this.btnResetear_Tri.Name = "btnResetear_Tri";
            this.btnResetear_Tri.Size = new System.Drawing.Size(75, 23);
            this.btnResetear_Tri.TabIndex = 5;
            this.btnResetear_Tri.Text = "Resetear";
            this.btnResetear_Tri.UseVisualStyleBackColor = true;
            this.btnResetear_Tri.Click += new System.EventHandler(this.btnResetear_Tri_Click);
            // 
            // btnSalir_Tri
            // 
            this.btnSalir_Tri.Location = new System.Drawing.Point(254, 187);
            this.btnSalir_Tri.Name = "btnSalir_Tri";
            this.btnSalir_Tri.Size = new System.Drawing.Size(75, 23);
            this.btnSalir_Tri.TabIndex = 6;
            this.btnSalir_Tri.Text = "Salir";
            this.btnSalir_Tri.UseVisualStyleBackColor = true;
            // 
            // lblResultadosInfo_Tri
            // 
            this.lblResultadosInfo_Tri.AutoSize = true;
            this.lblResultadosInfo_Tri.Location = new System.Drawing.Point(28, 244);
            this.lblResultadosInfo_Tri.Name = "lblResultadosInfo_Tri";
            this.lblResultadosInfo_Tri.Size = new System.Drawing.Size(63, 13);
            this.lblResultadosInfo_Tri.TabIndex = 7;
            this.lblResultadosInfo_Tri.Text = "Resultados:";
            this.lblResultadosInfo_Tri.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblAreaInfo_Tri
            // 
            this.lblAreaInfo_Tri.AutoSize = true;
            this.lblAreaInfo_Tri.Location = new System.Drawing.Point(28, 282);
            this.lblAreaInfo_Tri.Name = "lblAreaInfo_Tri";
            this.lblAreaInfo_Tri.Size = new System.Drawing.Size(32, 13);
            this.lblAreaInfo_Tri.TabIndex = 8;
            this.lblAreaInfo_Tri.Text = "Aréa:";
            this.lblAreaInfo_Tri.Click += new System.EventHandler(this.label5_Click);
            // 
            // lblPerimetroInfo_Tri
            // 
            this.lblPerimetroInfo_Tri.AutoSize = true;
            this.lblPerimetroInfo_Tri.Location = new System.Drawing.Point(31, 318);
            this.lblPerimetroInfo_Tri.Name = "lblPerimetroInfo_Tri";
            this.lblPerimetroInfo_Tri.Size = new System.Drawing.Size(54, 13);
            this.lblPerimetroInfo_Tri.TabIndex = 9;
            this.lblPerimetroInfo_Tri.Text = "Perimetro:";
            // 
            // lblGrafico_Tri
            // 
            this.lblGrafico_Tri.AutoSize = true;
            this.lblGrafico_Tri.Location = new System.Drawing.Point(354, 24);
            this.lblGrafico_Tri.Name = "lblGrafico_Tri";
            this.lblGrafico_Tri.Size = new System.Drawing.Size(44, 13);
            this.lblGrafico_Tri.TabIndex = 10;
            this.lblGrafico_Tri.Text = "Grafico:";
            // 
            // txtLado1_Tri
            // 
            this.txtLado1_Tri.Location = new System.Drawing.Point(156, 75);
            this.txtLado1_Tri.Name = "txtLado1_Tri";
            this.txtLado1_Tri.Size = new System.Drawing.Size(100, 20);
            this.txtLado1_Tri.TabIndex = 11;
            // 
            // txtLado2_Tri
            // 
            this.txtLado2_Tri.Location = new System.Drawing.Point(156, 112);
            this.txtLado2_Tri.Name = "txtLado2_Tri";
            this.txtLado2_Tri.Size = new System.Drawing.Size(100, 20);
            this.txtLado2_Tri.TabIndex = 12;
            // 
            // txtLado3_Tri
            // 
            this.txtLado3_Tri.Location = new System.Drawing.Point(156, 151);
            this.txtLado3_Tri.Name = "txtLado3_Tri";
            this.txtLado3_Tri.Size = new System.Drawing.Size(100, 20);
            this.txtLado3_Tri.TabIndex = 13;
            // 
            // lblArea_Tri
            // 
            this.lblArea_Tri.AutoSize = true;
            this.lblArea_Tri.Location = new System.Drawing.Point(142, 282);
            this.lblArea_Tri.Name = "lblArea_Tri";
            this.lblArea_Tri.Size = new System.Drawing.Size(0, 13);
            this.lblArea_Tri.TabIndex = 14;
            // 
            // lblPerimetro_Tri
            // 
            this.lblPerimetro_Tri.AutoSize = true;
            this.lblPerimetro_Tri.Location = new System.Drawing.Point(139, 318);
            this.lblPerimetro_Tri.Name = "lblPerimetro_Tri";
            this.lblPerimetro_Tri.Size = new System.Drawing.Size(0, 13);
            this.lblPerimetro_Tri.TabIndex = 15;
            // 
            // frmTriangulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPerimetro_Tri);
            this.Controls.Add(this.lblArea_Tri);
            this.Controls.Add(this.txtLado3_Tri);
            this.Controls.Add(this.txtLado2_Tri);
            this.Controls.Add(this.txtLado1_Tri);
            this.Controls.Add(this.lblGrafico_Tri);
            this.Controls.Add(this.lblPerimetroInfo_Tri);
            this.Controls.Add(this.lblAreaInfo_Tri);
            this.Controls.Add(this.lblResultadosInfo_Tri);
            this.Controls.Add(this.btnSalir_Tri);
            this.Controls.Add(this.btnResetear_Tri);
            this.Controls.Add(this.btnCacular_Tri);
            this.Controls.Add(this.lblLado3_triangulo);
            this.Controls.Add(this.lblLado2_triangulo);
            this.Controls.Add(this.lblLado1_triangulo);
            this.Controls.Add(this.lblEntrada_Tringlo);
            this.Name = "frmTriangulo";
            this.Text = "frmTriangulo";
            this.Load += new System.EventHandler(this.frmTriangulo_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmTriangulo_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEntrada_Tringlo;
        private System.Windows.Forms.Label lblLado1_triangulo;
        private System.Windows.Forms.Label lblLado2_triangulo;
        private System.Windows.Forms.Label lblLado3_triangulo;
        private System.Windows.Forms.Button btnCacular_Tri;
        private System.Windows.Forms.Button btnResetear_Tri;
        private System.Windows.Forms.Button btnSalir_Tri;
        private System.Windows.Forms.Label lblResultadosInfo_Tri;
        private System.Windows.Forms.Label lblAreaInfo_Tri;
        private System.Windows.Forms.Label lblPerimetroInfo_Tri;
        private System.Windows.Forms.Label lblGrafico_Tri;
        private System.Windows.Forms.TextBox txtLado1_Tri;
        private System.Windows.Forms.TextBox txtLado2_Tri;
        private System.Windows.Forms.TextBox txtLado3_Tri;
        private System.Windows.Forms.Label lblArea_Tri;
        private System.Windows.Forms.Label lblPerimetro_Tri;
    }
}