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
    public partial class frmHexagono : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmHexagono()
        {
            InitializeComponent();
        }

        private void frmHexagono_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[1];
            valores[0] = float.Parse(txtLado_Hex.Text);

            figura = controlador.CrearFigura("hexagono", valores);

            lblArea_Hex.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Hex.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Hex.Text = "";
            lblPerimetro_Hex.Text = "";
            txtLado_Hex.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmHexagono_Paint(object sender, PaintEventArgs e)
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
                float lado = float.Parse(txtLado_Hex.Text);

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
