using System;
using System.Globalization;
using System.Windows.Forms;

namespace pagos_de_estudiantes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cargar registros previos y refrescar UI
            RegistroPagosService.Load();
            RefrescarRegistroUI();
        }

        private void BtnPagar_Click(object sender, EventArgs e)
        {
            var matricula = txtMatricula.Text?.Trim();
            if (string.IsNullOrWhiteSpace(matricula))
            {
                MessageBox.Show("Ingrese la matrícula.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtMonto.Text, NumberStyles.Number | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double monto))
            {
                MessageBox.Show("Monto inválido. Use formato numérico (por ejemplo 1500.00).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IMetodoPago metodo;
            string metodoSeleccionado = cmbMetodoPago.SelectedItem?.ToString() ?? string.Empty;
            switch (metodoSeleccionado)
            {
                case "Tarjeta":
                    metodo = new PagoTarjeta();
                    break;
                case "Transferencia":
                    metodo = new PagoTransferencia();
                    break;
                default:
                    MessageBox.Show("Seleccione un método de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            // Polimorfismo: invocación a través de la interfaz
            var resultado = metodo.ProcesarPago(monto, matricula);
            MessageBox.Show(resultado, "Resultado del pago", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Registrar pago y actualizar UI
            var registro = new PagoRegistro
            {
                Matricula = matricula,
                Monto = monto,
                Metodo = metodoSeleccionado,
                Fecha = DateTime.Now
            };
            RegistroPagosService.Add(registro);
            RefrescarRegistroUI();

            // Opcional: limpiar inputs
            txtMonto.Text = string.Empty;
        }

        private void RefrescarRegistroUI()
        {
            lstRegistros.Items.Clear();
            foreach (var r in RegistroPagosService.Registros)
            {
                var texto = $"{r.Fecha:u}  -  Matrícula: {r.Matricula}  -  ${r.Monto:F2}  -  {r.Metodo}";
                lstRegistros.Items.Add(texto);
            }

            lblTotalPagos.Text = $"Total pagos: {RegistroPagosService.Count()}";
        }
    }
}
