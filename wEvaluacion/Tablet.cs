using System;

namespace wEvaluación
{
    /// <summary>
    /// Clase que representa una Tableta. Sobrescribe el cálculo de mantenimiento.
    /// </summary>
    public class Tablet : Dispositivo
    {
        public override double CalcularMantenimiento()
        {
            return CostoBase * 0.05;
        }
    }
}
