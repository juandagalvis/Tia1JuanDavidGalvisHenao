using System;

namespace wEvaluación
{
    /// <summary>
    /// Clase base que representa un dispositivo electrónico.
    /// Define propiedades comunes y un método virtual para calcular mantenimiento.
    /// </summary>
    public class Dispositivo
    {
        public string Nombre { get; set; }
        public double CostoBase { get; set; }

        /// <summary>
        /// Calcula el costo de mantenimiento base (10% del costo base).
        /// Este método es virtual para permitir sobreescritura en clases derivadas.
        /// </summary>
        public virtual double CalcularMantenimiento()
        {
            return CostoBase * 0.10;
        }
    }
}
