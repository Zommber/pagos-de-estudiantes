using System;
using System.Globalization;

namespace pagos_de_estudiantes
{
    public class PagoTransferencia : IMetodoPago
    {
        public string ProcesarPago(double monto, string matricula)
        {
            var montoStr = monto.ToString("F2", CultureInfo.InvariantCulture);
            return $"Transferencia SPEI por ${montoStr} recibida sin comisiones. Matrícula: {matricula}";
        }
    }
}
