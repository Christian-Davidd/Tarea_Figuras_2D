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
    public partial class frmCuadrado : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmCuadrado()
        {
            InitializeComponent();
        }

        private void lblEntrada_Click(object sender, EventArgs e)
        {

        }

        private void frmCuadrado_Load(object sender, EventArgs e)
        {

        }

        private void frmCuadrado_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }

        private void btnResetear_Cuadrado_Click(object sender, EventArgs e)
        {
            lblPerimetro_Cuadrado.Text = "";
            lblArea_Cuadrado.Text = "";
            txtLado_Cuadrado.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnCalcular_Cuadrado_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }

            controlador = new FiguraController();

            float[] valores = new float[1];
            valores[0] = float.Parse(txtLado_Cuadrado.Text);

            string tipo = "cuadrado";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Cuadrado.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Cuadrado.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float lado_valida = float.Parse(txtLado_Cuadrado.Text);

                if (lado_valida <= 0)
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
