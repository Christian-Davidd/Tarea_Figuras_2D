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

    public partial class frmCruz : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        public frmCruz()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarTipo()) return;

            controlador = new FiguraController();

            valores = new float[2];
            valores[0] = float.Parse(txtLargo_Cruz.Text);
            valores[1] = float.Parse(txtAncho_Cruz.Text);

            figura = controlador.CrearFigura("cruz", valores);

            lblArea_Cruz.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Cruz.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblArea_Cruz.Text = "";
            lblPerimetro_Cruz.Text = "";
            txtLargo_Cruz.Text = "";
            txtAncho_Cruz.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {

        }

        private void frmCruz_Paint(object sender, PaintEventArgs e)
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
                float largo = float.Parse(txtLargo_Cruz.Text);
                float ancho = float.Parse(txtAncho_Cruz.Text);

                if (largo <= 0 || ancho <= 0)
                {
                    MessageBox.Show("Ingrese valores mayores a 0");
                    return false;
                }

                if (ancho >= largo)
                {
                    MessageBox.Show("El ancho debe ser menor que el largo");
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

        private void frmCruz_Load(object sender, EventArgs e)
        {

        }
    }
}
