using System;
using System.Drawing;
using System.Linq;

namespace _2d_shapes.Model
{
    internal class Trebol_Figura : Figura
    {
        private float radio;

        public Trebol_Figura(float radio)
        {
            this.radio = radio;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double areaCirculo = Math.PI * Math.Pow(this.radio, 2);
            return 3 * areaCirculo * 0.75; 
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 2 * Math.PI * this.radio * 3 * 0.6;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float r = this.radio * escala;
            float h = (float)(Math.Sqrt(3) / 2 * r);
            float separacion = 0.78f;
            // Configura vertices de figura
            PointF C1 = new PointF(0, -h);
            PointF C2 = new PointF(-r * separacion, h);
            PointF C3 = new PointF(r * separacion, h);
            PointF[] centros = new PointF[] { C1, C2, C3 };
            float minX = centros.Min(c => c.X - r);
            float minY = centros.Min(c => c.Y - r);
            for (int i = 0; i < centros.Length; i++)
            {
                centros[i].X = centros[i].X - minX + x;
                centros[i].Y = centros[i].Y - minY + y;
            }
            foreach (var c in centros)
            {
            // Rellena interior de figura
                g.FillEllipse(Brushes.Green, c.X - r, c.Y - r, 2 * r, 2 * r);
            // Dibuja contorno de figura
                g.DrawEllipse(Pens.Green, c.X - r, c.Y - r, 2 * r, 2 * r);
            }
        }

    
    }
}