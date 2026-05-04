using System;
using System.Drawing;
using System.Linq;

namespace _2d_shapes.Model
{
    internal class Corazon_Figura : Figura
    {
        private float tam;

        public Corazon_Figura(float tam)
        {
            this.tam = tam;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return this.tam * this.tam * 10;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return this.tam * 20;
        }

        public void Graficar(Graphics g)
        {
            float x0 = 420;
            float y0 = 70;
            // Ajusta escala de valores
            float escala = this.tam * 1; 
            int n = 200; 
            // Configura vertices de figura
            PointF[] puntos = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                double t = Math.PI * 2 * i / (n - 1);
            // Define coordenadas iniciales
                double x = 16 * Math.Pow(Math.Sin(t), 3);
                double y = 13 * Math.Cos(t)
                         - 5 * Math.Cos(2 * t)
                         - 2 * Math.Cos(3 * t)
                         - Math.Cos(4 * t);
                float px = (float)(x * escala);
                float py = (float)(-y * escala);
                puntos[i] = new PointF(px, py);
            }
            float minX = puntos.Min(p => p.X);
            float minY = puntos.Min(p => p.Y);
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i].X = puntos[i].X - minX + x0;
                puntos[i].Y = puntos[i].Y - minY + y0;
            }
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Red, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Red, puntos);
        }
    }
}