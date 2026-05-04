using System;
using System.Drawing;
using System.Linq;

namespace _2d_shapes.Model
{
    internal class Octagono_Figura : Figura
    {
        private float lado;

        public Octagono_Figura(float lado)
        {
            this.lado = lado;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return 2 * (1 + Math.Sqrt(2)) * Math.Pow(this.lado, 2);
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 8 * this.lado;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float l = this.lado * escala;
            float R = (float)(l / (2 * Math.Sin(Math.PI / 8)));
            // Configura vertices de figura
            PointF[] puntos = new PointF[8];
            for (int i = 0; i < 8; i++)
            {
                double angulo = -Math.PI / 2 + i * (2 * Math.PI / 8);
                float px = R * (float)Math.Cos(angulo);
                float py = R * (float)Math.Sin(angulo);
                puntos[i] = new PointF(px, py);
            }
            float minX = puntos.Min(p => p.X);
            float minY = puntos.Min(p => p.Y);
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i].X = puntos[i].X - minX + x;
                puntos[i].Y = puntos[i].Y - minY + y;
            }
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Orange, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Orange, puntos);
        }
    }
}