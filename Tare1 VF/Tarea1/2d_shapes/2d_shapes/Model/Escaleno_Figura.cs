using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Escaleno_Figura : Figura
    {
        private float lado1;
        private float lado2;
        private float lado3;

        public Escaleno_Figura(float lado1, float lado2, float lado3)
        {
            this.lado1 = lado1;
            this.lado2 = lado2;
            this.lado3 = lado3;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double s = (this.lado1 + this.lado2 + this.lado3) / 2;
            double area = Math.Sqrt(s * (s - this.lado1) * (s - this.lado2) * (s - this.lado3));
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double perimetro = this.lado1 + this.lado2 + this.lado3;
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            float a = this.lado1;
            float b = this.lado2;
            float c = this.lado3;
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            float theta = (float)Math.Acos((b * b + a * a - c * c) / (2 * a * b));
            float xC = b * (float)Math.Cos(theta);
            float yC = b * (float)Math.Sin(theta);
            // Configura vertices de figura
            PointF A = new PointF(x, y);
            PointF B = new PointF(x + a, y);
            PointF C = new PointF(x + xC, y - yC); 
            float minY = Math.Min(A.Y, Math.Min(B.Y, C.Y));
            float desplazamiento = y - minY;
            A.Y += desplazamiento;
            B.Y += desplazamiento;
            C.Y += desplazamiento;
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Pink, new PointF[] { A, B, C });
            // Rellena interior de figura
            g.FillPolygon(Brushes.Pink, new PointF[] { A, B, C });
        }
    }
}