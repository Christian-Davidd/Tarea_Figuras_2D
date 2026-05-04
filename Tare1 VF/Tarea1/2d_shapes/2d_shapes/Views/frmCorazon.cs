using _2d_shapes.Controller;
using _2d_shapes.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes.Views
{
    public partial class frmCorazon : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmCorazon()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[1];
            valores[0] = float.Parse(txtTam_Corazon.Text);

            figura = controlador.CrearFigura("corazon", valores);

            lblArea_Corazon.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Corazon.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Corazon.Text = "";
            lblPerimetro_Corazon.Text = "";
            txtTam_Corazon.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void frmCorazon_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float tam = float.Parse(txtTam_Corazon.Text);

                if (tam <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }
            }
            catch
            {
                MessageBox.Show("Ingrese un numero valido");
                return false;
            }

            return true;
        }
    }
}
