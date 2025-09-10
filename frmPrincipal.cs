using System;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    /// <summary>
    /// Formulario principal que permite seleccionar la figura geométrica a calcular
    /// </summary>
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnRectangulo_Click(object sender, EventArgs e)
        {
            frmRectangulo frmRect = new frmRectangulo();
            frmRect.ShowDialog();
        }

        private void btnCirculo_Click(object sender, EventArgs e)
        {
            frmCirculo frmCirc = new frmCirculo();
            frmCirc.ShowDialog();
        }

        private void btnCuadrado_Click(object sender, EventArgs e)
        {
            frmCuadrado frmCuad = new frmCuadrado();
            frmCuad.ShowDialog();
        }

        private void btnTriangulo_Click(object sender, EventArgs e)
        {
            frmTriangulo frmTri = new frmTriangulo();
            frmTri.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
