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

namespace _2d_shapes
{
    public partial class frmRectangulo : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;

        public frmRectangulo()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void frmRectangulo_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblPerimetro.Text = "";
            lblArea.Text = "";
            txtLargo.Text = "";
            txtAncho.Text = "";
            figura = null;    
            this.Invalidate();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {   
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return ;
            }

            controlador = new FiguraController();

            float[] valores = new float[2];
            valores[0] = float.Parse(txtAncho.Text);
            valores[1] = float.Parse(txtLargo.Text);
            string tipo = "rectangulo";
            figura = controlador.CrearFigura(tipo, valores);
            lblArea.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro.Text = figura.CalcularPerimetro().ToString("F2");
            this.Invalidate();
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float ancho_valida = float.Parse(txtAncho.Text);
                float largo_valida = float.Parse(txtLargo.Text);
                if (ancho_valida <= 0 || largo_valida <= 0)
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

        private void frmRectangulo_Paint_1(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }
    }
}
