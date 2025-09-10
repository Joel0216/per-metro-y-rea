using System;

namespace Figuras
{
    /// <summary>
    /// Clase que representa un círculo
    /// </summary>
    public class Circulo : Figura
    {
        private double radio;

        /// <summary>
        /// Constructor por defecto
        /// </summary>
        public Circulo()
        {
            radio = 0;
        }

        /// <summary>
        /// Constructor con parámetro
        /// </summary>
        /// <param name="radio">Radio del círculo</param>
        public Circulo(double radio)
        {
            this.radio = ValidarValorPositivo(radio, "radio");
        }

        /// <summary>
        /// Propiedad para el radio del círculo
        /// </summary>
        public double Radio
        {
            get { return radio; }
            set { radio = ValidarValorPositivo(value, "radio"); }
        }

        /// <summary>
        /// Calcula el área del círculo
        /// </summary>
        public override double Area
        {
            get
            {
                return Math.PI * radio * radio;
            }
        }

        /// <summary>
        /// Calcula el perímetro (circunferencia) del círculo
        /// </summary>
        public override double Perimetro
        {
            get
            {
                return 2 * Math.PI * radio;
            }
        }
    }
}