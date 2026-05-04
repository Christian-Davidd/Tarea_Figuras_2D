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
    public partial class frmTrapecio : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmTrapecio()
        {
            InitializeComponent();
        }

        private void frmTrapecio_Load(object sender, EventArgs e)
        {

        }

        private void frmTrapecio_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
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
            valores[0] = float.Parse(txtBaseMayor_Trapecio.Text);
            valores[1] = float.Parse(txtBaseMenor_Trapecio.Text);
            valores[2] = float.Parse(txtAltura_Trapecio.Text);

            string tipo = "trapecio";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Trapecio.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Trapecio.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Trapecio.Text = "";
            lblArea_Trapecio.Text = "";
            txtBaseMenor_Trapecio.Text = "";
            txtBaseMayor_Trapecio.Text = "";
            txtAltura_Trapecio.Text = "";
            figura = null;
            this.Invalidate();
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float baseMayor_valida = float.Parse(txtBaseMayor_Trapecio.Text);
                float baseMenor_valida = float.Parse(txtBaseMenor_Trapecio.Text);
                float altura_valida = float.Parse(txtAltura_Trapecio.Text);

                if (baseMayor_valida <= 0 || baseMenor_valida <= 0 || altura_valida <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                // validacion bases
                if (baseMayor_valida <= baseMenor_valida)
                {
                    MessageBox.Show("La base mayor debe ser mayor que la base menor");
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
