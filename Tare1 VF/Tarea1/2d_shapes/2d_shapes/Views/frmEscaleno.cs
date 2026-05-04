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
    public partial class frmEscaleno : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmEscaleno()
        {
            InitializeComponent();
        }

        private void frmEscaleno_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }

        private void frmEscaleno_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }

            controlador = new FiguraController();

            float[] valores = new float[3];
            valores[0] = float.Parse(txtLado1_Escaleno.Text);
            valores[1] = float.Parse(txtLado2_Escaleno.Text);
            valores[2] = float.Parse(txtLado3_Escaleno.Text);

            string tipo = "escaleno";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Escaleno.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Escaleno.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Escaleno.Text = "";
            lblArea_Escaleno.Text = "";
            txtLado2_Escaleno.Text = "";
            txtLado1_Escaleno.Text = "";
            txtLado3_Escaleno.Text = "";
            figura = null;
            this.Invalidate();
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float lado1 = float.Parse(txtLado1_Escaleno.Text);
                float lado2 = float.Parse(txtLado2_Escaleno.Text);
                float lado3 = float.Parse(txtLado3_Escaleno.Text);

                if (lado1 <= 0 || lado2 <= 0 || lado3 <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                //Validación de triángulo 
                if (lado1 + lado2 <= lado3 ||
                    lado1 + lado3 <= lado2 ||
                    lado2 + lado3 <= lado1)
                {
                    MessageBox.Show("Los valores no forman un triángulo válido");
                    return false;
                }

                // Validar que sea escaleno
                if (lado1 == lado2 || lado1 == lado3 || lado2 == lado3)
                {
                    MessageBox.Show("Debe ser un triángulo escaleno (todos los lados diferentes)");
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
