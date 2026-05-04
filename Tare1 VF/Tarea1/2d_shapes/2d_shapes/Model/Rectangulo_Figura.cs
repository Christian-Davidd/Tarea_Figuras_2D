using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Rectangulo_Figura: Figura
    {
        private float ancho;
        private float largo;

        public Rectangulo_Figura(float largo,float ancho)
        {
            this.ancho = ancho;
            this.largo = largo;
        }
        public double CalcularArea()
        {
            // Calcula el area total
            double area = this.ancho * this.largo;
            return area;
        }
        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double perimetro =2*(this.ancho + this.largo);
            return perimetro;
        }
        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Dibuja contorno de figura
            g.DrawRectangle(Pens.Blue, x, y, this.largo, this.ancho);
            // Rellena interior de figura
            g.FillRectangle(Brushes.Blue,x, y,this.largo,this.ancho);
        }
    }
}
