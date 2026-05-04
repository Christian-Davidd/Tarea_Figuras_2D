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
    public partial class frmPie : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmPie()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[1];
            valores[0] = float.Parse(txtRadio_Pie.Text);

            figura = controlador.CrearFigura("pie", valores);

            lblArea_Pie.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Pie.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Pie.Text = "";
            lblPerimetro_Pie.Text = "";
            txtRadio_Pie.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void frmPie_Paint(object sender, PaintEventArgs e)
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
                float radio = float.Parse(txtRadio_Pie.Text);

                if (radio <= 0)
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

        private void lblGrafico_Click(object sender, EventArgs e)
        {

        }
    }
}
