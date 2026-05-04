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
    public partial class frmCirculo : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmCirculo()
        {
            InitializeComponent();
        }

        private void lblLado_Cuadrado_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcula_Circulo_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }

            controlador = new FiguraController();

            float[] valores = new float[1];
            valores[0] = float.Parse(txtLado_Circulo.Text);

            string tipo = "circulo";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Circulo.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Circulo.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float radio_valida = float.Parse(txtLado_Circulo.Text);

                if (radio_valida <= 0)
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

        private void btnResetear_Circulo_Click(object sender, EventArgs e)
        {
            lblPerimetro_Circulo.Text = "";
            lblArea_Circulo.Text = "";
            txtLado_Circulo.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmCirculo_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }

        private void frmCirculo_Load(object sender, EventArgs e)
        {

        }
    }
}
