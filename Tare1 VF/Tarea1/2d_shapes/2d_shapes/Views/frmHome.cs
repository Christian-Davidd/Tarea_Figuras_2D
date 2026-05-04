using _2d_shapes.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2d_shapes
{
    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private IEnumerable<Control> GetAllControls(Control container)
        {
            List<Control> controlList = new List<Control>();
            foreach (Control c in container.Controls)
            {
                controlList.Add(c);
                controlList.AddRange(GetAllControls(c));
            }
            return controlList;
        }

        private void ApplyTheme(Form childForm)
        {
            childForm.BackColor = Color.FromArgb(45, 45, 48);
            childForm.ForeColor = Color.White;
            childForm.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            var allControls = GetAllControls(childForm).ToList();
            var textboxes = allControls.OfType<TextBox>().ToList();
            var labels = allControls.OfType<Label>().ToList();

            foreach (var txt in textboxes)
            {
                var correspondingLabel = labels
                    .Where(lbl => lbl.Parent == txt.Parent && lbl.Location.X < txt.Location.X && Math.Abs(lbl.Location.Y - txt.Location.Y) < 20)
                    .OrderBy(lbl => txt.Location.X - lbl.Location.X)
                    .FirstOrDefault();

                if (correspondingLabel != null)
                {
                    correspondingLabel.Location = new Point(correspondingLabel.Location.X, txt.Location.Y + 2);
                }
            }

            foreach (Control control in childForm.Controls)
            {
                ApplyThemeToControl(control);
            }
        }

        private void ApplyThemeToControl(Control control)
        {
            control.ForeColor = Color.White;

            if (control is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = Color.FromArgb(0, 122, 204); 
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;
            }
            else if (control is TextBox txt)
            {
                txt.BackColor = Color.FromArgb(30, 30, 30);
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.ForeColor = Color.White;
            }
            else if (control is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                if (lbl.Name == "titulo_figura")
                {
                    lbl.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
                    lbl.ForeColor = Color.White;

                    lbl.BackColor = Color.FromArgb(0, 122, 204);

                    lbl.TextAlign = ContentAlignment.MiddleCenter;

                    lbl.BorderStyle = BorderStyle.FixedSingle;

                    lbl.Padding = new Padding(10);
                }
            }
            else if (control is Panel pnl)
            {
                pnl.BackColor = Color.FromArgb(45, 45, 48);
                foreach (Control c in pnl.Controls)
                {
                    ApplyThemeToControl(c);
                }
            }
            else if (control is GroupBox gb)
            {
                gb.ForeColor = Color.FromArgb(0, 122, 204);
                foreach (Control c in gb.Controls)
                {
                    ApplyThemeToControl(c);
                }
            }
        }

        private void frmHome_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(28, 28, 28);
            this.ForeColor = Color.White;

            menuStrip1.BackColor = Color.FromArgb(45, 45, 48);
            menuStrip1.ForeColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
        }

        private void exampleToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void graphicsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void shapesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void shapesToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void miRectanguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRectangulo frmRectangulo = new frmRectangulo();
            frmRectangulo.MdiParent = this;
            frmRectangulo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmRectangulo);
            frmRectangulo.Show();
        }

        private void miTrianguloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTriangulo frmtriangulo = new frmTriangulo();
            frmtriangulo.MdiParent = this;
            frmtriangulo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmtriangulo);
            frmtriangulo.Show();
        }

        private void miHexagonoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHexagono frmHexagono = new frmHexagono();
            frmHexagono.MdiParent = this;
            frmHexagono.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmHexagono);
            frmHexagono.Show();
        }

        private void miCuadradoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCuadrado frmCuadrado = new frmCuadrado();
            frmCuadrado.MdiParent = this;
            frmCuadrado.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCuadrado);
            frmCuadrado.Show();
        }

        private void miCírculoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void miCirculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCirculo frmCirculo = new frmCirculo();
            frmCirculo.MdiParent = this;
            frmCirculo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCirculo);
            frmCirculo.Show();
        }

        private void miElipseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmElipse frmElipse = new frmElipse();
            frmElipse.MdiParent = this;
            frmElipse.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmElipse);
            frmElipse.Show();
        }

        private void miPentagonoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPentagono frmPentagono = new frmPentagono();
            frmPentagono.MdiParent = this;
            frmPentagono.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmPentagono);
            frmPentagono.Show();
        }

        private void miParalelogramoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmParalelogramo frmParalelogramo = new frmParalelogramo();
            frmParalelogramo.MdiParent = this;
            frmParalelogramo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmParalelogramo);
            frmParalelogramo.Show();
        }

        private void miTrapecioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrapecio frmTrapecio = new frmTrapecio();
            frmTrapecio.MdiParent = this;
            frmTrapecio.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmTrapecio);
            frmTrapecio.Show();
        }

        private void miToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEstrella frmEstrella = new frmEstrella();
            frmEstrella.MdiParent = this;
            frmEstrella.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmEstrella);
            frmEstrella.Show();
        }

        private void miEscalenoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEscaleno frmEscaleno = new frmEscaleno();
            frmEscaleno.MdiParent = this;
            frmEscaleno.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmEscaleno);
            frmEscaleno.Show();
        }

        private void miRomboToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRombo frmRombo = new frmRombo();
            frmRombo.MdiParent = this;
            frmRombo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmRombo);
            frmRombo.Show();
        }

        private void miTrebolToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmTrebol frmTrebol = new frmTrebol();
            frmTrebol.MdiParent = this;
            frmTrebol.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmTrebol);
            frmTrebol.Show();
        }

        private void miCrecienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

            frmCreciente frmCreciente = new frmCreciente();
            frmCreciente.MdiParent = this;
            frmCreciente.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCreciente);
            frmCreciente.Show();
        }

        private void miCruzToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCruz frmCruz = new frmCruz();
            frmCruz.MdiParent = this;
            frmCruz.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCruz);
            frmCruz.Show();
        }

        private void miSemicirculoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmSemicirculo frmSemicirculo = new frmSemicirculo();
            frmSemicirculo.MdiParent = this;
            frmSemicirculo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmSemicirculo);
            frmSemicirculo.Show();
        }

        private void miCometaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCometa frmCometa = new frmCometa();
            frmCometa.MdiParent = this;
            frmCometa.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCometa);
            frmCometa.Show();
        }

        private void miOctagonoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmOctagono frmOctagono = new frmOctagono();
            frmOctagono.MdiParent = this;
            frmOctagono.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmOctagono);
            frmOctagono.Show();
        }

        private void miPieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPie frmPie = new frmPie();
            frmPie.MdiParent = this;
            frmPie.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmPie);
            frmPie.Show();
        }

        private void miCorazonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCorazon frmCorazon = new frmCorazon();
            frmCorazon.MdiParent = this;
            frmCorazon.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCorazon);
            frmCorazon.Show();
        }

        private void miParalelogramoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmParalelogramo frmParalelogramo = new frmParalelogramo();
            frmParalelogramo.MdiParent = this;
            frmParalelogramo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmParalelogramo);
            frmParalelogramo.Show();
        }

        private void miTrapecioToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmTrapecio frmTrapecio = new frmTrapecio();
            frmTrapecio.MdiParent = this;
            frmTrapecio.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmTrapecio);
            frmTrapecio.Show();
        }

        private void miRomboToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmRombo frmRombo = new frmRombo();
            frmRombo.MdiParent = this;
            frmRombo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmRombo);
            frmRombo.Show();
        }

        private void miCometaToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCometa frmCometa = new frmCometa();
            frmCometa.MdiParent = this;
            frmCometa.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCometa);
            frmCometa.Show();
        }

        private void miCruzToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCruz frmCruz = new frmCruz();
            frmCruz.MdiParent = this;
            frmCruz.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCruz);
            frmCruz.Show();
        }

        private void miTrianguloToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmTriangulo frmtriangulo = new frmTriangulo();
            frmtriangulo.MdiParent = this;
            frmtriangulo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmtriangulo);
            frmtriangulo.Show();
        }

        private void miEscalenoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmEscaleno frmEscaleno = new frmEscaleno();
            frmEscaleno.MdiParent = this;
            frmEscaleno.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmEscaleno);
            frmEscaleno.Show();
        }

        private void miCirculoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCirculo frmCirculo = new frmCirculo();
            frmCirculo.MdiParent = this;
            frmCirculo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCirculo);
            frmCirculo.Show();
        }

        private void miPieToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmPie frmPie = new frmPie();
            frmPie.MdiParent = this;
            frmPie.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmPie);
            frmPie.Show();
        }

        private void miSemicirculoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmSemicirculo frmSemicirculo = new frmSemicirculo();
            frmSemicirculo.MdiParent = this;
            frmSemicirculo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmSemicirculo);
            frmSemicirculo.Show();
        }

        private void miCorazonToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCorazon frmCorazon = new frmCorazon();
            frmCorazon.MdiParent = this;
            frmCorazon.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCorazon);
            frmCorazon.Show();
        }

        private void miTrebolToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmTrebol frmTrebol = new frmTrebol();
            frmTrebol.MdiParent = this;
            frmTrebol.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmTrebol);
            frmTrebol.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void miCuadradoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCuadrado frmCuadrado = new frmCuadrado();
            frmCuadrado.MdiParent = this;
            frmCuadrado.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCuadrado);
            frmCuadrado.Show();
        }

        private void miRectanguloToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmRectangulo frmRectangulo = new frmRectangulo();
            frmRectangulo.MdiParent = this;
            frmRectangulo.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmRectangulo);
            frmRectangulo.Show();
        }

        private void miElipseToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmElipse frmElipse = new frmElipse();
            frmElipse.MdiParent = this;
            frmElipse.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmElipse);
            frmElipse.Show();
        }

        private void miCrecienteToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmCreciente frmCreciente = new frmCreciente();
            frmCreciente.MdiParent = this;
            frmCreciente.WindowState = FormWindowState.Maximized;
            ApplyTheme(frmCreciente);
            frmCreciente.Show();
        }
    }
}
