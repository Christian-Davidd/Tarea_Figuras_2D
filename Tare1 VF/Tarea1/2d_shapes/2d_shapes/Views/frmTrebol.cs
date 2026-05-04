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
    public partial class frmTrebol : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;

        public frmTrebol()
        {
            InitializeComponent();
        }

        private void frmTrebol_Load(object sender, EventArgs e)
        {

        }
        private Boolean ValidarTipo()
        {
            try
            {
                float radio = float.Parse(txtRadio_Trebol.Text);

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

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[1];
            valores[0] = float.Parse(txtRadio_Trebol.Text);

            string tipo = "trebol";

            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Trebol.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Trebol.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Trebol.Text = "";
            lblPerimetro_Trebol.Text = "";
            txtRadio_Trebol.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmTrebol_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }

        private void lblAncho_Click(object sender, EventArgs e)
        {

        }

        private void lblGrafico_Click(object sender, EventArgs e)
        {

        }
    }
}
