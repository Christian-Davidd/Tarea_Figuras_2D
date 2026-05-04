using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Pentagono_Figura : Figura
    {
        private float lado;

        public Pentagono_Figura(float lado)
        {
            this.lado = lado;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = (5 * this.lado * this.lado) / (4 * Math.Tan(Math.PI / 5));
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double perimetro = 5 * this.lado;
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400; 
            float y = 70; 
            // Ajusta escala de valores
            float escala = 1f; 
            float radio = this.lado * escala;
            // Configura vertices de figura
            PointF[] puntos = new PointF[5];
            for (int i = 0; i < 5; i++)
            {
                double angulo = -Math.PI / 2 + i * 2 * Math.PI / 5;
                float px = radio * (float)Math.Cos(angulo);
                float py = radio * (float)Math.Sin(angulo);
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
            g.DrawPolygon(Pens.White, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.White, puntos);
        }
    }
}