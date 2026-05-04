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
    public partial class frmElipse : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmElipse()
        {
            InitializeComponent();
        }

        private void btnCalcular_Elipse_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }

            controlador = new FiguraController();

            float[] valores = new float[2];
            valores[1] = float.Parse(txtEjeMayor_Elipse.Text);
            valores[0] = float.Parse(txtEjeMenor_Elipse.Text);

            string tipo = "elipse";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Elipse.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Elipse.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Elipse_Click(object sender, EventArgs e)
        {
            lblPerimetro_Elipse.Text = "";
            lblArea_Elipse.Text = "";
            txtEjeMayor_Elipse.Text = "";
            txtEjeMenor_Elipse.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmElipse_Paint(object sender, PaintEventArgs e)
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
                float ejeMayor_valida = float.Parse(txtEjeMayor_Elipse.Text);
                float ejeMenor_valida = float.Parse(txtEjeMenor_Elipse.Text);

                if (ejeMayor_valida <= 0 || ejeMenor_valida <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                //  Validacion Elipse
                if (ejeMayor_valida <= ejeMenor_valida)
                {
                    MessageBox.Show("El eje mayor debe ser mayor que el eje menor");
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

        private void frmElipse_Load(object sender, EventArgs e)
        {

        }
    }
}
