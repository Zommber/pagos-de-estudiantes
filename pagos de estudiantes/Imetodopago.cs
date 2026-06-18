using System;

namespace pagos_de_estudiantes
{
    public interface IMetodoPago
    {
        string ProcesarPago(double monto, string matricula);
    }
}
