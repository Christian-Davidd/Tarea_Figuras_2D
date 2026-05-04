using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Rombo_Figura : Figura
    {
        private float diagonalMayor;
        private float diagonalMenor;

        public Rombo_Figura(float diagonalMayor, float diagonalMenor)
        {
            this.diagonalMayor = diagonalMayor;
            this.diagonalMenor = diagonalMenor;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = (this.diagonalMayor * this.diagonalMenor) / 2;
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double lado = Math.Sqrt(
                Math.Pow(this.diagonalMayor / 2, 2) +
                Math.Pow(this.diagonalMenor / 2, 2)
            );
            double perimetro = 4 * lado;
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            float D = this.diagonalMayor;
            float d = this.diagonalMenor;
            // Configura vertices de figura
            PointF A = new PointF(x + D / 2, y);
            PointF B = new PointF(x + D, y + d / 2);
            PointF C = new PointF(x + D / 2, y + d);
            PointF Dp = new PointF(x, y + d / 2);
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Yellow, new PointF[] { A, B, C, Dp });
            // Rellena interior de figura
            g.FillPolygon(Brushes.Yellow, new PointF[] { A, B, C, Dp });
        }
    }
}