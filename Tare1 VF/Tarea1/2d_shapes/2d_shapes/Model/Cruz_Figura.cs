using System;
using System.Drawing;

namespace _2d_shapes.Model
{
    internal class Cruz_Figura : Figura
    {
        private float largo;
        private float ancho;

        public Cruz_Figura(float largo, float ancho)
        {
            this.largo = largo;
            this.ancho = ancho;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double areaVertical = this.largo * this.ancho;
            double areaHorizontal = this.largo * this.ancho;
            double interseccion = this.ancho * this.ancho;
            return areaVertical + areaHorizontal - interseccion;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 8 * this.ancho + 4 * (this.largo - this.ancho);
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float L = this.largo * escala;
            float A = this.ancho * escala;
            float cx = x + L / 2;
            float cy = y + L / 2;
            RectangleF vertical = new RectangleF(
                cx - A / 2,
                y,
                A,
                L
            );
            RectangleF horizontal = new RectangleF(
                x,
                cy - A / 2,
                L,
                A
            );
            // Rellena interior de figura
            g.FillRectangle(Brushes.Magenta, vertical);
            g.FillRectangle(Brushes.Magenta, horizontal);
            // Dibuja contorno de figura
            g.DrawRectangle(Pens.Magenta, vertical.X, vertical.Y, vertical.Width, vertical.Height);
            g.DrawRectangle(Pens.Magenta, horizontal.X, horizontal.Y, horizontal.Width, horizontal.Height);
        }
    }
}