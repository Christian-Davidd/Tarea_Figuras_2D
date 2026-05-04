using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Estrella_Figura : Figura
    {
        private float radioExterior;
        private float radioInterior;

        public Estrella_Figura(float radioExterior, float radioInterior)
        {
            this.radioExterior = radioExterior;
            this.radioInterior = radioInterior;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = (5 * this.radioExterior * this.radioInterior) / 2;
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double lado = Math.Sqrt(
                Math.Pow(this.radioExterior, 2) +
                Math.Pow(this.radioInterior, 2) -
                2 * this.radioExterior * this.radioInterior * Math.Cos(Math.PI / 5)
            );
            double perimetro = 10 * lado;
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float rExt = this.radioExterior * escala;
            float rInt = this.radioInterior * escala;
            // Configura vertices de figura
            PointF[] puntos = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angulo = -Math.PI / 2 + i * Math.PI / 5;
                float radio = (i % 2 == 0) ? rExt : rInt;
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
            g.DrawPolygon(Pens.Green, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Green, puntos);
        }

    }
}