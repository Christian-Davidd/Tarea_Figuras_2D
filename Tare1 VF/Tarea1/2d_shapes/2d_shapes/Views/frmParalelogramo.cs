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
    public partial class frmParalelogramo : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmParalelogramo()
        {
            InitializeComponent();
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
            valores[0] = float.Parse(txtBase_Paralelogramo.Text);
            valores[1] = float.Parse(txtAltura_Paralelogramo.Text);

            string tipo = "paralelogramo";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Paralelogramo.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Paralelogramo.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Paralelogramo.Text = "";
            lblArea_Paralelogramo.Text = "";
            txtAltura_Paralelogramo.Text = "";
            txtBase_Paralelogramo.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmParalelogramo_Paint(object sender, PaintEventArgs e)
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
                float base_valida = float.Parse(txtBase_Paralelogramo.Text);
                float altura_valida = float.Parse(txtAltura_Paralelogramo.Text);

                if (base_valida <= 0 || altura_valida <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                // Evitar deformacion del grrafico (muy alto o muy plano)
                if (altura_valida > base_valida * 3)
                {
                    MessageBox.Show("La altura es demasiado grande respecto a la base");
                    return false;
                }

                if (base_valida > altura_valida * 5)
                {
                    MessageBox.Show("La base es demasiado grande respecto a la altura");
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

        private void lblAncho_Click(object sender, EventArgs e)
        {

        }

        private void frmParalelogramo_Load(object sender, EventArgs e)
        {

        }
    }
}
