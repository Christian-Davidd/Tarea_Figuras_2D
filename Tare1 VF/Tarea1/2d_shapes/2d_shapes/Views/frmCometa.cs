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
    public partial class frmCometa : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmCometa()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[2];
            valores[0] = float.Parse(txtDiagonalV_Cometa.Text);
            valores[1] = float.Parse(txtDiagonalH_Cometa.Text);

            figura = controlador.CrearFigura("cometa", valores);

            lblArea_Cometa.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Cometa.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Cometa.Text = "";
            lblPerimetro_Cometa.Text = "";
            txtDiagonalV_Cometa.Text = "";
            txtDiagonalH_Cometa.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void frmCometa_Paint(object sender, PaintEventArgs e)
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
                float dv = float.Parse(txtDiagonalV_Cometa.Text);
                float dh = float.Parse(txtDiagonalH_Cometa.Text);

                if (dv <= 0 || dh <= 0)
                {
                    MessageBox.Show("Ingrese valores mayores a 0");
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
