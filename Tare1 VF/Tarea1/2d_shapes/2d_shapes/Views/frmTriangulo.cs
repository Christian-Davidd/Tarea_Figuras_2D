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
    public partial class frmTriangulo : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmTriangulo()
        {
            InitializeComponent();
        }

        private void frmTriangulo_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnResetear_Tri_Click(object sender, EventArgs e)
        {
            lblArea_Tri.Text = "";
            lblPerimetro_Tri.Text = "";
            txtLado1_Tri.Text = "";
            txtLado2_Tri.Text = "";
            txtLado3_Tri.Text = "";
            figura = null;
            this.Invalidate();

        }
        private Boolean ValidarTipo()
        {
            try
            {
                float lado1 = float.Parse(txtLado1_Tri.Text);
                float lado2 = float.Parse(txtLado2_Tri.Text);
                float lado3 = float.Parse(txtLado3_Tri.Text);
                if (lado1 <= 0 || lado2 <= 0 || lado3 <=0 )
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
        private Boolean ValidarTriangulo(float a, float b, float c)
        {
            if (a <= 0 || b <= 0 || c <= 0)
            {
                MessageBox.Show("Datos del trinagulo incorrectos");
                return false;
            }
                

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                MessageBox.Show("Datos del trinagulo incorrectos");
                 return false;
            }
               

            return true;
        }

        private void btnCacular_Tri_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }
            validacion_tipo = ValidarTriangulo(float.Parse(txtLado1_Tri.Text),
                 float.Parse(txtLado2_Tri.Text), float.Parse(txtLado3_Tri.Text));
            if (validacion_tipo == false)
            {
                return;
            }
            controlador = new FiguraController();

            valores = new float[3];
            valores[0] = float.Parse(txtLado1_Tri.Text);
            valores[1] = float.Parse(txtLado2_Tri.Text);
            valores[2] = float.Parse(txtLado3_Tri.Text);
            string tipo = "triangulo";
            figura = controlador.CrearFigura(tipo, valores);
            lblArea_Tri.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Tri.Text = figura.CalcularPerimetro().ToString("F2");
            this.Invalidate();


        }

        private void frmTriangulo_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }
    }
}
