using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2d_shapes.Model
{
    internal class Paralelogramo_Figura : Figura
    {
        private float base_lado;
        private float altura;

        public Paralelogramo_Figura(float base_lado, float altura)
        {
            this.base_lado = base_lado;
            this.altura = altura;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            double area = this.base_lado * this.altura;
            return area;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double perimetro = 2 * (this.base_lado + this.altura);
            return perimetro;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 400;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float baseEscalada = this.base_lado * escala;
            float alturaEscalada = this.altura * escala;
            float inclinacion = -baseEscalada / 4;
            // Configura vertices de figura
            PointF A = new PointF(0, 0);
            PointF B = new PointF(baseEscalada, 0);
            PointF C = new PointF(baseEscalada + inclinacion, alturaEscalada);
            PointF D = new PointF(inclinacion, alturaEscalada);
            PointF[] puntos = new PointF[] { A, B, C, D };
            float minX = puntos.Min(p => p.X);
            float minY = puntos.Min(p => p.Y);
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i].X = puntos[i].X - minX + x;
                puntos[i].Y = puntos[i].Y - minY + y;
            }
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Brown, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Brown, puntos);
        }
    }
}