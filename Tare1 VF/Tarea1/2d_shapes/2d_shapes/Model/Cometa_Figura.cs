using System;
using System.Drawing;

namespace _2d_shapes.Model
{
    internal class Cometa_Figura : Figura
    {
        private float dV; // diagonal vertical
        private float dH; // diagonal horizontal

        public Cometa_Figura(float dV, float dH)
        {
            this.dV = dV;
            this.dH = dH;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return (this.dV * this.dH) / 2;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            double lado = Math.Sqrt(Math.Pow(this.dV / 2, 2) + Math.Pow(this.dH / 2, 2));
            return 4 * lado;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float dv = this.dV * escala;
            float dh = this.dH * escala;
            float parteArriba = dv * 0.35f;
            float parteAbajo = dv * 0.65f;
            float cx = x + dh / 2;
            // Configura vertices de figura
            PointF A = new PointF(cx, y);                         
            PointF B = new PointF(x + dh, y + parteArriba);       
            PointF C = new PointF(cx, y + dv);                    
            PointF D = new PointF(x, y + parteArriba);            
            PointF[] puntos = new PointF[] { A, B, C, D };
            // Dibuja contorno de figura
            g.DrawPolygon(Pens.Blue, puntos);
            // Rellena interior de figura
            g.FillPolygon(Brushes.Blue, puntos);
        }
    }
}