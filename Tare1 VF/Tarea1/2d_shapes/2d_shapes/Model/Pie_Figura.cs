using System;
using System.Drawing;

namespace _2d_shapes.Model
{
    internal class Pie_Figura : Figura
    {
        private float radio;

        public Pie_Figura(float radio)
        {
            this.radio = radio;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return (3.0 / 4.0) * Math.PI * Math.Pow(this.radio, 2);
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return (3.0 / 2.0) * Math.PI * this.radio + 2 * this.radio;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float r = this.radio * escala;
            Rectangle rect = new Rectangle(
                (int)x,
                (int)y,
                (int)(2 * r),
                (int)(2 * r)
            );
            // Rellena interior de figura
            g.FillPie(Brushes.DarkBlue, rect, 0, 270);
            // Dibuja contorno de figura
            g.DrawArc(Pens.DarkBlue, rect, 0, 270);
            float cx = x + r;
            float cy = y + r;
            double ang1 = 270 * Math.PI / 180;
            double ang2 = 0 * Math.PI / 180;
            // Configura vertices de figura
            PointF p1 = new PointF(cx + r * (float)Math.Cos(ang1), cy + r * (float)Math.Sin(ang1));
            PointF p2 = new PointF(cx + r * (float)Math.Cos(ang2), cy + r * (float)Math.Sin(ang2));
            g.DrawLine(Pens.DarkBlue, cx, cy, p1.X, p1.Y);
            g.DrawLine(Pens.DarkBlue, cx, cy, p2.X, p2.Y);
        }
    }
}