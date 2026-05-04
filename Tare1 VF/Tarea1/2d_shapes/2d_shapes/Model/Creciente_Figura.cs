using System;
using System.Drawing;

namespace _2d_shapes.Model
{
    internal class Creciente_Figura : Figura
    {
        private float radio;

        public Creciente_Figura(float radio)
        {
            this.radio = radio;
        }

        public double CalcularArea()
        {
            // Calcula el area total
            return Math.PI * Math.Pow(this.radio, 2) * 0.6;
        }

        public double CalcularPerimetro()
        {
            // Calcula perimetro de figura
            return 2 * Math.PI * this.radio;
        }

        public void Graficar(Graphics g)
        {
            // Define coordenadas iniciales
            float x = 420;
            float y = 70;
            // Ajusta escala de valores
            float escala = 1f;
            float r = this.radio * escala;
            float cx1 = x + r;
            float cy1 = y + r;
            float desplazamiento = r * 0.5f;
            float cx2 = cx1;
            float cy2 = cy1 - desplazamiento; 
            var pathGrande = new System.Drawing.Drawing2D.GraphicsPath();
            var pathCorte = new System.Drawing.Drawing2D.GraphicsPath();
            pathGrande.AddEllipse(cx1 - r, cy1 - r, 2 * r, 2 * r);
            pathCorte.AddEllipse(cx2 - r, cy2 - r, 2 * r, 2 * r);
            Region region = new Region(pathGrande);
            region.Exclude(pathCorte);
            // Rellena interior de figura
            g.FillRegion(Brushes.Orange, region);
        }
    }
}