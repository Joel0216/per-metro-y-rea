using System;

namespace Figuras
{
    /// <summary>
    /// Clase que representa un triángulo
    /// </summary>
    public class Triangulo : Figura
    {
        private double baseTriangulo;
        private double altura;
        private double lado1;
        private double lado2;
        private double lado3;

        /// <summary>
        /// Constructor por defecto
        /// </summary>
        public Triangulo()
        {
            baseTriangulo = 0;
            altura = 0;
            lado1 = 0;
            lado2 = 0;
            lado3 = 0;
        }

        /// <summary>
        /// Constructor para triángulo con base y altura (para área)
        /// </summary>
        /// <param name="baseTriangulo">Base del triángulo</param>
        /// <param name="altura">Altura del triángulo</param>
        public Triangulo(double baseTriangulo, double altura)
        {
            this.baseTriangulo = ValidarValorPositivo(baseTriangulo, "base");
            this.altura = ValidarValorPositivo(altura, "altura");
        }

        /// <summary>
        /// Constructor para triángulo con tres lados (para perímetro)
        /// </summary>
        /// <param name="lado1">Primer lado</param>
        /// <param name="lado2">Segundo lado</param>
        /// <param name="lado3">Tercer lado</param>
        public Triangulo(double lado1, double lado2, double lado3, bool esPerimetro)
        {
            this.lado1 = ValidarValorPositivo(lado1, "lado 1");
            this.lado2 = ValidarValorPositivo(lado2, "lado 2");
            this.lado3 = ValidarValorPositivo(lado3, "lado 3");
            
            // Validar que los lados puedan formar un triángulo
            if (!EsTrianguloValido(lado1, lado2, lado3))
            {
                throw new ArgumentException("Los lados proporcionados no pueden formar un triángulo válido.");
            }
        }

        /// <summary>
        /// Propiedad para la base del triángulo
        /// </summary>
        public double Base
        {
            get { return baseTriangulo; }
            set { baseTriangulo = ValidarValorPositivo(value, "base"); }
        }

        /// <summary>
        /// Propiedad para la altura del triángulo
        /// </summary>
        public double Altura
        {
            get { return altura; }
            set { altura = ValidarValorPositivo(value, "altura"); }
        }

        /// <summary>
        /// Propiedad para el primer lado
        /// </summary>
        public double Lado1
        {
            get { return lado1; }
            set { lado1 = ValidarValorPositivo(value, "lado 1"); }
        }

        /// <summary>
        /// Propiedad para el segundo lado
        /// </summary>
        public double Lado2
        {
            get { return lado2; }
            set { lado2 = ValidarValorPositivo(value, "lado 2"); }
        }

        /// <summary>
        /// Propiedad para el tercer lado
        /// </summary>
        public double Lado3
        {
            get { return lado3; }
            set { lado3 = ValidarValorPositivo(value, "lado 3"); }
        }

        /// <summary>
        /// Calcula el área del triángulo
        /// </summary>
        public override double Area
        {
            get
            {
                return (baseTriangulo * altura) / 2;
            }
        }

        /// <summary>
        /// Calcula el perímetro del triángulo
        /// </summary>
        public override double Perimetro
        {
            get
            {
                return lado1 + lado2 + lado3;
            }
        }

        /// <summary>
        /// Valida si tres lados pueden formar un triángulo válido
        /// </summary>
        /// <param name="a">Primer lado</param>
        /// <param name="b">Segundo lado</param>
        /// <param name="c">Tercer lado</param>
        /// <returns>True si es un triángulo válido</returns>
        private bool EsTrianguloValido(double a, double b, double c)
        {
            return (a + b > c) && (a + c > b) && (b + c > a);
        }
    }
}
