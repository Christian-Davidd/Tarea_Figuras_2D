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
    public partial class frmOctagono : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmOctagono()
        {
            InitializeComponent();
        }

        private void frmOctagono_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[1];
            valores[0] = float.Parse(txtLado_Oct.Text);

            figura = controlador.CrearFigura("octagono", valores);

            lblArea_Oct.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Oct.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Oct.Text = "";
            lblPerimetro_Oct.Text = "";
            txtLado_Oct.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmOctagono_Paint(object sender, PaintEventArgs e)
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
                float lado = float.Parse(txtLado_Oct.Text);

                if (lado <= 0)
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
