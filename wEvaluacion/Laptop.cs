using System;

namespace wEvaluación
{
    /// <summary>
    /// Clase que representa una Laptop. Sobrescribe el cálculo de mantenimiento.
    /// </summary>
    public class Laptop : Dispositivo
    {
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.15;
        }
    }
}
