using System;
using System.Drawing;
using System.Linq;

namespace _2d_shapes.Model
{
    internal class Hexagono_Figura : Figura
    {
        private float lado;

        public Hexagono_Figura(float lado)
        {
            this.lado = lado;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return (3 * Math.Sqrt(3) / 2) * Math.Pow(this.lado, 2);
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 6 * this.lado;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float l = this.lado * escala;
            // Configura vertices de figura
            PointF[] puntos = new PointF[6];
            for (int i = 0; i < 6; i++)
            {
                double angulo = Math.PI / 3 * i; 
                float px = l * (float)Math.Cos(angulo);
                float py = l * (float)Math.Sin(angulo);
                puntos[i] = new PointF(px, -py); 
            }
            float minX = puntos.Min(p => p.X);
            float minY = puntos.Min(p => p.Y);
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i].X = puntos[i].X - minX + x;
                puntos[i].Y = puntos[i].Y - minY + y;
            }
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Cyan, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Cyan, puntos);
        }
    }
}