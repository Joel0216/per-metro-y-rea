using System;
using System.Windows.Forms;

namespace Figuras
{
    /// <summary>
    /// Formulario para calcular área y perímetro de un cuadrado
    /// </summary>
    public partial class frmCuadrado : Form
    {
        public frmCuadrado()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que el campo no esté vacío
                if (string.IsNullOrWhiteSpace(txtLado.Text))
                {
                    MessageBox.Show("Por favor, ingrese el valor del lado.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Convertir y validar el valor
                double lado = Convert.ToDouble(txtLado.Text);

                // Crear el cuadrado y calcular
                Cuadrado cuadrado = new Cuadrado(lado);

                // Mostrar resultados
                lblAreaResultado.Text = cuadrado.Area.ToString("F2");
                lblPerimetroResultado.Text = cuadrado.Perimetro.ToString("F2");

                // Mostrar la sección de resultados
                gbResultados.Visible = true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese un valor numérico válido.", "Error de Formato", 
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
            txtLado.Clear();
            lblAreaResultado.Text = "0.00";
            lblPerimetroResultado.Text = "0.00";
            gbResultados.Visible = false;
            txtLado.Focus();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtLado_KeyPress(object sender, KeyPressEventArgs e)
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
