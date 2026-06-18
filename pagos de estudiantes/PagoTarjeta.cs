using System;
using System.Globalization;

namespace pagos_de_estudiantes
{
    public class PagoTarjeta : IMetodoPago
    {
        public string ProcesarPago(double monto, string matricula)
        {
            var montoStr = monto.ToString("F2", CultureInfo.InvariantCulture);
            return $"Se cobró ${montoStr} a la tarjeta con comisión del 2%. Matrícula: {matricula}";
        }
    }
}
