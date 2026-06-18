using System;

namespace pagos_de_estudiantes
{
    public class PagoRegistro
    {
        public string Matricula { get; set; } = string.Empty;
        public double Monto { get; set; }
        public string Metodo { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
