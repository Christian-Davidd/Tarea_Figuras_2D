using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes.Model
{
    internal class Cuadrado_Figura : Figura
    {
        private float lado;

        public Cuadrado_Figura(float lado)
        {
            this.lado = lado;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return this.lado * this.lado;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 4 * this.lado;
        }

        public void Graficar(Graphics g)
        {
            float l = this.lado;
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Configura vertices de figura
            PointF A = new PointF(x, y);
            PointF B = new PointF(x + l, y);
            PointF C = new PointF(x + l, y + l);
            PointF D = new PointF(x, y + l);
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Violet, new PointF[] { A, B, C, D });
            // Rellena interior de figura
            g.FillPolygon(Brushes.Violet, new PointF[] { A, B, C, D });
        }
    }
}