using _2d_shapes.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Controller
{
    internal class FiguraController
    {
        public Figura CrearFigura(string tipo, float[] valores)
        {
            return Factory.Crear(tipo, valores); 
        }

    }
}
