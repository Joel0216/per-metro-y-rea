using System;

namespace Figuras
{
    /// <summary>
    /// Clase que representa un cuadrado
    /// </summary>
    public class Cuadrado : Figura
    {
        private double lado;

        /// <summary>
        /// Constructor por defecto
        /// </summary>
        public Cuadrado()
        {
            lado = 0;
        }

        /// <summary>
        /// Constructor con parámetro
        /// </summary>
        /// <param name="lado">Lado del cuadrado</param>
        public Cuadrado(double lado)
        {
            this.lado = ValidarValorPositivo(lado, "lado");
        }

        /// <summary>
        /// Propiedad para el lado del cuadrado
        /// </summary>
        public double Lado
        {
            get { return lado; }
            set { lado = ValidarValorPositivo(value, "lado"); }
        }

        /// <summary>
        /// Calcula el área del cuadrado
        /// </summary>
        public override double Area
        {
            get
            {
                return lado * lado;
            }
        }

        /// <summary>
        /// Calcula el perímetro del cuadrado
        /// </summary>
        public override double Perimetro
        {
            get
            {
                return 4 * lado;
            }
        }
    }
}
