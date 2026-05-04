using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Trapecio_Figura : Figura
    {
        private float baseMayor;
        private float baseMenor;
        private float altura;

        public Trapecio_Figura(float baseMayor, float baseMenor, float altura)
        {
            this.baseMayor = baseMayor;
            this.baseMenor = baseMenor;
            this.altura = altura;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = ((this.baseMayor + this.baseMenor) / 2) * this.altura;
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double lado = Math.Sqrt(Math.Pow((this.baseMayor - this.baseMenor) / 2, 2) + Math.Pow(this.altura, 2));
            double perimetro = this.baseMayor + this.baseMenor + 2 * lado;
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float B = this.baseMayor * escala;
            float b = this.baseMenor * escala;
            float h = this.altura * escala;
            float desplazamiento = (B - b) / 2;
            // Configura vertices de figura
            PointF A = new PointF(0, 0);
            PointF Bp = new PointF(B, 0);
            PointF C = new PointF(B - desplazamiento, -h);
            PointF D = new PointF(desplazamiento, -h);
            PointF[] puntos = new PointF[] { A, Bp, C, D };
            float minX = puntos.Min(p => p.X);
            float minY = puntos.Min(p => p.Y);
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i].X = puntos[i].X - minX + x;
                puntos[i].Y = puntos[i].Y - minY + y;
            }
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Red, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Red, puntos);
        }
    }
}