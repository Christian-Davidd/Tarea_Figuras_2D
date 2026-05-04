using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes.Model

{
    internal class Triangulo_Figura : Figura
    {
        private float base_lado;
        private float altura;
        private float lado3;
        public Triangulo_Figura(float base_lado, float altura, float lado3)
        {
            this.base_lado = base_lado;
            this.altura = altura;
            this.lado3 = lado3;
        }
        public double CalcularArea()
        {
            // Calcula el area total
            double s = (this.altura + this.base_lado + this.lado3) / 2;
            return Math.Sqrt(s * (s - this.altura) * (s - this.base_lado) * (s - this.lado3));
        }
        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double perimetro = this.base_lado + this.altura + this.lado3;
            return perimetro;
        }
        public void Graficar(Graphics g)
        {
            float a = this.altura;
            float b = this.base_lado;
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
            g.DrawPolygon(Pens.Red, new PointF[] { A, B, C });
            // Rellena interior de figura
            g.FillPolygon(Brushes.Red, new PointF[] { A, B, C });
        }

    }
}