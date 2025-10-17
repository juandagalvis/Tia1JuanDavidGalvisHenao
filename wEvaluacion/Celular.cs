using System;

namespace wEvaluación
{
    /// <summary>
    /// Clase que representa un Celular. Sobrescribe el cálculo de mantenimiento.
    /// </summary>
    public class Celular : Dispositivo
    {
        /// <summary>
        /// Cálculo específico para celular (monto fijo).
        /// </summary>
        public override double CalcularMantenimiento()
        {
            return 100000; // Ejemplo fijo
        }
    }
}
