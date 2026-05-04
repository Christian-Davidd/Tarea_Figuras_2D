using System;
using System.Drawing;

namespace _2d_shapes.Model
{
    internal class Semicirculo_Figura : Figura
    {
        private float radio;

        public Semicirculo_Figura(float radio)
        {
            this.radio = radio;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return (Math.PI * Math.Pow(this.radio, 2)) / 2;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return Math.PI * this.radio + 2 * this.radio;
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
            g.FillPie(Brushes.Blue, rect, 180, 180);
            // Dibuja contorno de figura
            g.DrawArc(Pens.Blue, rect, 180, 180);
            g.DrawLine(Pens.Blue, x, y + r, x + 2 * r, y + r);
        }
    }
}