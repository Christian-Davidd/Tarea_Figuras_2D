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
    public partial class frmRombo : Form
    {
        private Figura figura;
        private FiguraController controlador;
        private float[] valores;
        private string tipo;
        public frmRombo()
        {
            InitializeComponent();
        }

        private void frmRombo_Paint(object sender, PaintEventArgs e)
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
                float diagMayor = float.Parse(txtDiagonalMayor_Rombo.Text);
                float diagMenor = float.Parse(txtDiagonalMenor_Rombo.Text);

                if (diagMayor <= 0 || diagMenor <= 0)
                {
                    MessageBox.Show("Ingrese un numero mayor a 0");
                    return false;
                }

                // validar diagonales
                if (diagMayor <= diagMenor)
                {
                    MessageBox.Show("La diagonal mayor debe ser mayor que la diagonal menor");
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

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            Boolean validacion_tipo = ValidarTipo();
            if (validacion_tipo == false)
            {
                return;
            }

            controlador = new FiguraController();

            float[] valores = new float[2];
            valores[1] = float.Parse(txtDiagonalMayor_Rombo.Text);
            valores[0] = float.Parse(txtDiagonalMenor_Rombo.Text);

            string tipo = "rombo";
            figura = controlador.CrearFigura(tipo, valores);

            lblArea_Rombo.Text = figura.CalcularArea().ToString("F2");
            lblPerimetro_Rombo.Text = figura.CalcularPerimetro().ToString("F2");

            this.Invalidate();
        }

        private void btnResetear_Click(object sender, EventArgs e)
        {
            lblPerimetro_Rombo.Text = "";
            lblArea_Rombo.Text = "";
            txtDiagonalMenor_Rombo.Text = "";
            txtDiagonalMayor_Rombo.Text = "";
            figura = null;
            this.Invalidate();
        }

        private void frmRombo_Load(object sender, EventArgs e)
        {

        }

        private void lblEntrada_Click(object sender, EventArgs e)
        {

        }
    }
}
