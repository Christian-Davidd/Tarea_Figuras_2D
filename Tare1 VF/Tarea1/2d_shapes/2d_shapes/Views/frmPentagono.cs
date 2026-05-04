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
    public partial class frmPentagono : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmPentagono()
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

            float[] valores = new float[1];
            valores[0] = float.Parse(txtLado_Pentagono.Text);

            string tipo = "pentagono";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Pentagono.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Pentagono.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Pentagono.Text = "";
            lblArea_Pentagono.Text = "";
            txtLado_Pentagono.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void btnResetear_Paint(object sender, PaintEventArgs e)
        {
            
        }
        private Boolean ValidarTipo()
        {
            try
            {
                float lado_valida = float.Parse(txtLado_Pentagono.Text);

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

        private void lblEntrada_Click(object sender, EventArgs e)
        {

        }

        private void frmPentagono_Load(object sender, EventArgs e)
        {

        }

        private void frmPentagono_Paint(object sender, PaintEventArgs e)
        {
            if (figura != null)
            {
                figura.Graficar(e.Graphics);
            }
        }
    }
}
