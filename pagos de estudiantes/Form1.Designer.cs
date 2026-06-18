using System;
using System.Windows.Forms;
using System.Drawing;

namespace pagos_de_estudiantes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtMatricula;
        private TextBox txtMonto;
        private ComboBox cmbMetodoPago;
        private Button btnPagar;
        private Label lblMatricula;
        private Label lblMonto;
        private Label lblMetodo;

        // Nuevos controles para el registro
        private ListBox lstRegistros;
        private Label lblTotalPagos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtMatricula = new TextBox();
            this.txtMonto = new TextBox();
            this.cmbMetodoPago = new ComboBox();
            this.btnPagar = new Button();
            this.lblMatricula = new Label();
            this.lblMonto = new Label();
            this.lblMetodo = new Label();

            this.lstRegistros = new ListBox();
            this.lblTotalPagos = new Label();

            SuspendLayout();
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Location = new Point(20, 18);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new Size(60, 20);
            this.lblMatricula.Text = "Matrícula:";
            // 
            // txtMatricula
            // 
            this.txtMatricula.Location = new Point(20, 40);
            this.txtMatricula.Name = "txtMatricula";
            this.txtMatricula.Size = new Size(300, 27);
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new Point(20, 80);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new Size(48, 20);
            this.lblMonto.Text = "Monto:";
            // 
            // txtMonto
            // 
            this.txtMonto.Location = new Point(20, 102);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.Size = new Size(300, 27);
            // 
            // lblMetodo
            // 
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new Point(20, 142);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new Size(120, 20);
            this.lblMetodo.Text = "Método de pago:";
            // 
            // cmbMetodoPago
            // 
            this.cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMetodoPago.Location = new Point(20, 164);
            this.cmbMetodoPago.Name = "cmbMetodoPago";
            this.cmbMetodoPago.Size = new Size(300, 28);
            this.cmbMetodoPago.Items.AddRange(new object[] { "Tarjeta", "Transferencia" });
            this.cmbMetodoPago.SelectedIndex = 0;
            // 
            // btnPagar
            // 
            this.btnPagar.Location = new Point(20, 210);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new Size(100, 30);
            this.btnPagar.Text = "Pagar";
            this.btnPagar.UseVisualStyleBackColor = true;
            this.btnPagar.Click += new EventHandler(this.BtnPagar_Click);

            // 
            // lstRegistros
            // 
            this.lstRegistros.Location = new Point(340, 40);
            this.lstRegistros.Name = "lstRegistros";
            this.lstRegistros.Size = new Size(620, 200);
            // 
            // lblTotalPagos
            // 
            this.lblTotalPagos.AutoSize = true;
            this.lblTotalPagos.Location = new Point(340, 18);
            this.lblTotalPagos.Name = "lblTotalPagos";
            this.lblTotalPagos.Size = new Size(100, 20);
            this.lblTotalPagos.Text = "Total pagos: 0";

            // 
            // Form1
            // 
            this.ClientSize = new Size(980, 300);
            this.Controls.Add(this.lblMatricula);
            this.Controls.Add(this.txtMatricula);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMetodo);
            this.Controls.Add(this.cmbMetodoPago);
            this.Controls.Add(this.btnPagar);

            this.Controls.Add(this.lblTotalPagos);
            this.Controls.Add(this.lstRegistros);

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pasarela de Pagos - Colegiatura";
            this.Load += new EventHandler(this.Form1_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
