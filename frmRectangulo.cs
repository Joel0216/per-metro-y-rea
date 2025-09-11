using System;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    /// <summary>
    /// Formulario para calcular área y perímetro de un rectángulo
    /// </summary>
    public partial class frmRectangulo : Form
    {
        public frmRectangulo()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que los campos no estén vacíos
                if (string.IsNullOrWhiteSpace(txtBase.Text) || string.IsNullOrWhiteSpace(txtAltura.Text))
                {
                    MessageBox.Show("Por favor, ingrese valores en ambos campos.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Convertir y validar los valores
                double baseRect = Convert.ToDouble(txtBase.Text);
                double altura = Convert.ToDouble(txtAltura.Text);

                // Crear el rectángulo y calcular
                Rectangulo rectangulo = new Rectangulo(baseRect, altura);

                // Mostrar resultados
                lblAreaResultado.Text = rectangulo.Area.ToString("F2");
                lblPerimetroResultado.Text = rectangulo.Perimetro.ToString("F2");

                // Dibujar el rectángulo
                DibujarRectangulo(baseRect, altura);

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
            lblAreaResultado.Text = "0.00";
            lblPerimetroResultado.Text = "0.00";
            gbResultados.Visible = false;
            
            // Limpiar el dibujo
            picRectangulo.Image = null;
            
            txtBase.Focus();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtBase_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtAltura_KeyPress(object sender, KeyPressEventArgs e)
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
        /// Dibuja un rectángulo en el PictureBox
        /// </summary>
        /// <param name="baseRect">Base del rectángulo</param>
        /// <param name="altura">Altura del rectángulo</param>
        private void DibujarRectangulo(double baseRect, double altura)
        {
            // Crear un bitmap del tamaño del PictureBox
            Bitmap bitmap = new Bitmap(picRectangulo.Width, picRectangulo.Height);
            Graphics g = Graphics.FromImage(bitmap);
            
            // Configurar el gráfico para mejor calidad
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            
            // Calcular el tamaño del rectángulo (escalado para que quepa en el PictureBox)
            int maxWidth = picRectangulo.Width - 40;
            int maxHeight = picRectangulo.Height - 40;
            
            // Calcular la escala manteniendo la proporción
            double scaleX = maxWidth / baseRect;
            double scaleY = maxHeight / altura;
            double scale = Math.Min(scaleX, scaleY) * 0.8; // Usar 80% del espacio disponible
            
            int width = (int)(baseRect * scale);
            int height = (int)(altura * scale);
            
            // Calcular la posición centrada
            int x = (picRectangulo.Width - width) / 2;
            int y = (picRectangulo.Height - height) / 2;
            
            // Crear el rectángulo
            Rectangle rect = new Rectangle(x, y, width, height);
            
            // Dibujar el rectángulo con relleno y borde
            using (SolidBrush brush = new SolidBrush(Color.LightCyan))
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
                // Etiqueta de la base
                string baseText = $"Base: {baseRect:F1}";
                SizeF baseTextSize = g.MeasureString(baseText, font);
                g.DrawString(baseText, font, textBrush, 
                    x + (width - baseTextSize.Width) / 2, y - 20);
                
                // Etiqueta de la altura
                string alturaText = $"Altura: {altura:F1}";
                g.DrawString(alturaText, font, textBrush, x - 60, y + (height - 10) / 2);
            }
            
            // Asignar la imagen al PictureBox
            picRectangulo.Image = bitmap;
        }
    }
}
