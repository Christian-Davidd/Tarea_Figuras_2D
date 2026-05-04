using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal interface Figura
    {
        double CalcularArea();
        double CalcularPerimetro();
        void Graficar(Graphics g);
    }
}
