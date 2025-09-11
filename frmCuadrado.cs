using System;
using System.Drawing;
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

                // Dibujar el cuadrado
                DibujarCuadrado(lado);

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
            
            // Limpiar el dibujo
            picCuadrado.Image = null;
            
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
            if (e.KeyChar == '.' && (sender as TextBox)?.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Dibuja un cuadrado en el PictureBox
        /// </summary>
        /// <param name="lado">Longitud del lado del cuadrado</param>
        private void DibujarCuadrado(double lado)
        {
            // Crear un bitmap del tamaño del PictureBox
            Bitmap bitmap = new Bitmap(picCuadrado.Width, picCuadrado.Height);
            Graphics g = Graphics.FromImage(bitmap);
            
            // Configurar el gráfico para mejor calidad
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            
            // Calcular el tamaño del cuadrado (escalado para que quepa en el PictureBox)
            int maxSize = Math.Min(picCuadrado.Width - 20, picCuadrado.Height - 20);
            int size = (int)(maxSize * 0.8); // Usar 80% del espacio disponible
            
            // Calcular la posición centrada
            int x = (picCuadrado.Width - size) / 2;
            int y = (picCuadrado.Height - size) / 2;
            
            // Crear el rectángulo
            Rectangle rect = new Rectangle(x, y, size, size);
            
            // Dibujar el cuadrado con relleno y borde
            using (SolidBrush brush = new SolidBrush(Color.LightBlue))
            {
                g.FillRectangle(brush, rect);
            }
            
            using (Pen pen = new Pen(Color.DarkBlue, 2))
            {
                g.DrawRectangle(pen, rect);
            }
            
            // Dibujar etiquetas de dimensiones
            using (Font font = new Font("Arial", 8, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                // Etiqueta del lado
                string ladoText = $"Lado: {lado:F1}";
                SizeF textSize = g.MeasureString(ladoText, font);
                g.DrawString(ladoText, font, textBrush, 
                    x + (size - textSize.Width) / 2, y - 20);
            }
            
            // Asignar la imagen al PictureBox
            picCuadrado.Image = bitmap;
        }
    }
}
