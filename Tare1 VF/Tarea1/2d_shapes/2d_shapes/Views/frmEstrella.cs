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

    public partial class frmEstrella : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmEstrella()
        {
            InitializeComponent();
        }

        private void frmEstrella_Paint(object sender, PaintEventArgs e)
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

            float[] valores = new float[2];
            valores[0] = float.Parse(txtRadioExterior_Estrella.Text);
            valores[1] = float.Parse(txtRadioInterior_Estrella.Text);

            string tipo = "estrella";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Estrella.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Estrella.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Estrella.Text = "";
            lblArea_Estrella.Text = "";
            txtRadioExterior_Estrella.Text = "";
            txtRadioInterior_Estrella.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmEstrella_Load(object sender, EventArgs e)
        {

        }
        private Boolean ValidarTipo()
        {
            try
            {
                float radioExterior_valida = float.Parse(txtRadioExterior_Estrella.Text);
                float radioInterior_valida = float.Parse(txtRadioInterior_Estrella.Text);

                if (radioExterior_valida <= 0 || radioInterior_valida <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                // Validacion Estrella puntas
                if (radioInterior_valida >= radioExterior_valida)
                {
                    MessageBox.Show("El radio exterior debe ser mayor que el radio interior");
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
