using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes.Model
{
    internal class Elipse_Figura : Figura
    {
        private float ejeMayor;
        private float ejeMenor;

        public Elipse_Figura(float ejeMayor, float ejeMenor)
        {
            this.ejeMayor = ejeMayor;
            this.ejeMenor = ejeMenor;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = Math.PI * this.ejeMayor * this.ejeMenor;
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double a = this.ejeMayor;
            double b = this.ejeMenor;
            double perimetro = Math.PI * (3 * (a + b) - Math.Sqrt((3 * a + b) * (a + 3 * b)));
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Dibuja contorno de figura
            g.DrawEllipse(Pens.Purple, x, y, this.ejeMayor * 2, this.ejeMenor * 2);
            // Rellena interior de figura
            g.FillEllipse(Brushes.Purple, x, y, this.ejeMayor * 2, this.ejeMenor * 2);
        }
        
    }
}