using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Factory
    {
        public static Figura Crear(string tipo, float[] valores)
        {
            switch (tipo)
            {
                case "rectangulo":
                    return new Rectangulo_Figura(valores[0], valores[1]);
                    break;
                case "triangulo":
                    return new Triangulo_Figura(valores[0], valores[1], valores[2]);
                    break;
                case "cuadrado":
                    return new Cuadrado_Figura(valores[0]);
                    break;
                case "circulo":
                    return new Circulo_Figura(valores[0]);
                    break;
                case "elipse":
                    return new Elipse_Figura(valores[0], valores[1]);
                    break;
                case "pentagono":
                    return new Pentagono_Figura(valores[0]);
                    break;
                case "paralelogramo":
                    return new Paralelogramo_Figura(valores[0], valores[1]);
                    break;
                case "trapecio":
                    return new Trapecio_Figura(valores[0], valores[1], valores[2]);
                    break;
                case "estrella":
                    return new Estrella_Figura(valores[0], valores[1]);
                    break;
                case "escaleno":
                    return new Escaleno_Figura(valores[0], valores[1], valores[2]);
                    break;
                case "rombo":
                    return new Rombo_Figura(valores[0], valores[1]);
                    break;
                case "trebol":
                    return new Trebol_Figura(valores[0]);
                    break;
                case "hexagono":
                    return new Hexagono_Figura(valores[0]);
                    break;
                case "creciente":
                    return new Creciente_Figura(valores[0]);
                    break;
                case "cruz":
                    return new Cruz_Figura(valores[0], valores[1]);
                    break;
                case "semicirculo":
                    return new Semicirculo_Figura(valores[0]);
                    break;
                case "cometa":
                    return new Cometa_Figura(valores[0], valores[1]);
                    break;
                case "octagono":
                    return new Octagono_Figura(valores[0]);
                    break;
                case "pie":
                    return new Pie_Figura(valores[0]);
                    break;
                case "corazon":
                    return new Corazon_Figura(valores[0]);
                    break;
                default:
                    throw new ArgumentException("Tipo no válido");
            }
        }
    }
}
