using System;

namespace Figuras
{
    /// <summary>
    /// Clase que representa un rectángulo
    /// </summary>
    public class Rectangulo : Figura
    {
        private double baseRectangulo;
        private double altura;

        /// <summary>
        /// Constructor por defecto
        /// </summary>
        public Rectangulo()
        {
            baseRectangulo = 0;
            altura = 0;
        }

        /// <summary>
        /// Constructor con parámetros
        /// </summary>
        /// <param name="baseRectangulo">Base del rectángulo</param>
        /// <param name="altura">Altura del rectángulo</param>
        public Rectangulo(double baseRectangulo, double altura)
        {
            this.baseRectangulo = ValidarValorPositivo(baseRectangulo, "base");
            this.altura = ValidarValorPositivo(altura, "altura");
        }

        /// <summary>
        /// Propiedad para la base del rectángulo
        /// </summary>
        public double Base
        {
            get { return baseRectangulo; }
            set { baseRectangulo = ValidarValorPositivo(value, "base"); }
        }

        /// <summary>
        /// Propiedad para la altura del rectángulo
        /// </summary>
        public double Altura
        {
            get { return altura; }
            set { altura = ValidarValorPositivo(value, "altura"); }
        }

        /// <summary>
        /// Calcula el área del rectángulo
        /// </summary>
        public override double Area
        {
            get
            {
                return baseRectangulo * altura;
            }
        }

        /// <summary>
        /// Calcula el perímetro del rectángulo
        /// </summary>
        public override double Perimetro
        {
            get
            {
                return 2 * (baseRectangulo + altura);
            }
        }
    }
}