using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes.Model
{
    internal class Circulo_Figura : Figura
    {
        private float radio;

        public Circulo_Figura(float radio)
        {
            this.radio = radio;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return Math.PI * this.radio * this.radio;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 2 * Math.PI * this.radio;
        }

        public void Graficar(Graphics g)
        {
            float r = this.radio;
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Dibuja contorno de figura
            g.DrawEllipse(Pens.Olive, x, y, r * 2, r * 2);
            // Rellena interior de figura
            g.FillEllipse(Brushes.Olive, x, y, r * 2, r * 2);
        }
    }
}