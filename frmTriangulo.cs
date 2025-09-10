using System;
using System.Windows.Forms;

namespace Figuras
{
    /// <summary>
    /// Formulario para calcular área y perímetro de un triángulo
    /// </summary>
    public partial class frmTriangulo : Form
    {
        public frmTriangulo()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(txtBase.Text) || string.IsNullOrWhiteSpace(txtAltura.Text) ||
                    string.IsNullOrWhiteSpace(txtLado1.Text) || string.IsNullOrWhiteSpace(txtLado2.Text) ||
                    string.IsNullOrWhiteSpace(txtLado3.Text))
                {
                    MessageBox.Show("Por favor, ingrese valores en todos los campos.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Convertir y validar los valores
                double baseTriangulo = Convert.ToDouble(txtBase.Text);
                double altura = Convert.ToDouble(txtAltura.Text);
                double lado1 = Convert.ToDouble(txtLado1.Text);
                double lado2 = Convert.ToDouble(txtLado2.Text);
                double lado3 = Convert.ToDouble(txtLado3.Text);

                // Crear el triángulo y calcular
                Triangulo triangulo = new Triangulo(baseTriangulo, altura);
                triangulo.Lado1 = lado1;
                triangulo.Lado2 = lado2;
                triangulo.Lado3 = lado3;

                // Mostrar resultados
                lblAreaResultado.Text = triangulo.Area.ToString("F2");
                lblPerimetroResultado.Text = triangulo.Perimetro.ToString("F2");

                // Mostrar la sección de resultados
                gbResultados.Visible = true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos.", "Error de Formato", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBase.Clear();
            txtAltura.Clear();
            txtLado1.Clear();
            txtLado2.Clear();
            txtLado3.Clear();
            lblAreaResultado.Text = "0.00";
            lblPerimetroResultado.Text = "0.00";
            gbResultados.Visible = false;
            txtBase.Focus();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBase_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarEntradaNumerica(sender, e);
        }

        private void txtAltura_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarEntradaNumerica(sender, e);
        }

        private void txtLado1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarEntradaNumerica(sender, e);
        }

        private void txtLado2_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarEntradaNumerica(sender, e);
        }

        private void txtLado3_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidarEntradaNumerica(sender, e);
        }

        /// <summary>
        /// Método para validar entrada numérica
        /// </summary>
        /// <param name="sender">Control que genera el evento</param>
        /// <param name="e">Argumentos del evento</param>
        private void ValidarEntradaNumerica(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, punto decimal y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
    }
}
