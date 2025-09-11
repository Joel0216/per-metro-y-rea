using System;
using System.Drawing;
using System.Windows.Forms;

namespace Figuras
{
    /// <summary>
    /// Formulario para calcular área y perímetro de un círculo
    /// </summary>
    public partial class frmCirculo : Form
    {
        public frmCirculo()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que el campo no esté vacío
                if (string.IsNullOrWhiteSpace(txtRadio.Text))
                {
                    MessageBox.Show("Por favor, ingrese el valor del radio.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Convertir y validar el valor
                double radio = Convert.ToDouble(txtRadio.Text);

                // Crear el círculo y calcular
                Circulo circulo = new Circulo(radio);

                // Mostrar resultados
                lblAreaResultado.Text = circulo.Area.ToString("F2");
                lblPerimetroResultado.Text = circulo.Perimetro.ToString("F2");

                // Dibujar el círculo
                DibujarCirculo(radio);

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
            txtRadio.Clear();
            lblAreaResultado.Text = "0.00";
            lblPerimetroResultado.Text = "0.00";
            gbResultados.Visible = false;
            
            // Limpiar el dibujo
            picCirculo.Image = null;
            
            txtRadio.Focus();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtRadio_KeyPress(object sender, KeyPressEventArgs e)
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
        /// Dibuja un círculo en el PictureBox
        /// </summary>
        /// <param name="radio">Radio del círculo</param>
        private void DibujarCirculo(double radio)
        {
            // Crear un bitmap del tamaño del PictureBox
            Bitmap bitmap = new Bitmap(picCirculo.Width, picCirculo.Height);
            Graphics g = Graphics.FromImage(bitmap);
            
            // Configurar el gráfico para mejor calidad
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            
            // Calcular el tamaño del círculo (escalado para que quepa en el PictureBox)
            int maxSize = Math.Min(picCirculo.Width - 40, picCirculo.Height - 40);
            int diameter = (int)(maxSize * 0.8); // Usar 80% del espacio disponible
            
            // Calcular la posición centrada
            int x = (picCirculo.Width - diameter) / 2;
            int y = (picCirculo.Height - diameter) / 2;
            
            // Crear el rectángulo para el círculo
            Rectangle rect = new Rectangle(x, y, diameter, diameter);
            
            // Dibujar el círculo con relleno y borde
            using (SolidBrush brush = new SolidBrush(Color.LightGreen))
            {
                g.FillEllipse(brush, rect);
            }
            
            using (Pen pen = new Pen(Color.DarkGreen, 2))
            {
                g.DrawEllipse(pen, rect);
            }
            
            // Dibujar el radio como una línea desde el centro hasta el borde
            int centerX = x + diameter / 2;
            int centerY = y + diameter / 2;
            int radiusEndX = centerX + diameter / 2;
            int radiusEndY = centerY;
            
            using (Pen radiusPen = new Pen(Color.Red, 2))
            {
                g.DrawLine(radiusPen, centerX, centerY, radiusEndX, radiusEndY);
            }
            
            // Dibujar etiquetas de dimensiones
            using (Font font = new Font("Arial", 8, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            {
                // Etiqueta del radio
                string radioText = $"Radio: {radio:F1}";
                SizeF radioTextSize = g.MeasureString(radioText, font);
                g.DrawString(radioText, font, textBrush, 
                    centerX + diameter / 4, centerY - 10);
                
                // Etiqueta del centro
                string centroText = "Centro";
                SizeF centroTextSize = g.MeasureString(centroText, font);
                g.DrawString(centroText, font, textBrush, 
                    centerX - centroTextSize.Width / 2, centerY + 5);
            }
            
            // Asignar la imagen al PictureBox
            picCirculo.Image = bitmap;
        }
    }
}
