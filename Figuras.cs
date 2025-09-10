using System;

namespace Figuras
{
    /// <summary>
    /// Clase base abstracta para todas las figuras geométricas
    /// </summary>
    public abstract class Figura
    {
        /// <summary>
        /// Propiedad abstracta para calcular el área de la figura
        /// </summary>
        public abstract double Area { get; }

        /// <summary>
        /// Propiedad abstracta para calcular el perímetro de la figura
        /// </summary>
        public abstract double Perimetro { get; }

        /// <summary>
        /// Método para validar que un valor sea positivo
        /// </summary>
        /// <param name="valor">Valor a validar</param>
        /// <param name="nombreParametro">Nombre del parámetro para el mensaje de error</param>
        /// <returns>Valor validado</returns>
        protected double ValidarValorPositivo(double valor, string nombreParametro)
        {
            if (valor <= 0)
            {
                throw new ArgumentException($"El {nombreParametro} debe ser mayor que cero.");
            }
            return valor;
        }
    }
}