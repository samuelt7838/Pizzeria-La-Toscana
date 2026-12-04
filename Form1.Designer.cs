
using System.Drawing;
using System.Windows.Forms;

namespace pizzería_La_Toscana
{
    partial class frmPedidos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();

            grpCliente = new GroupBox();
            lblNombre = new Label();
            textBox1 = new TextBox();
            lblTelefono = new Label();
            textBox2 = new TextBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();

            grpTamano = new GroupBox();
            rbPersonal = new RadioButton();
            rbMediana = new RadioButton();
            rbFamiliar = new RadioButton();

            grpExtras = new GroupBox();
            chkQueso = new CheckBox();
            chkPepperoni = new CheckBox();
            chkVegetales = new CheckBox();

            grpEntrega = new GroupBox();
            rbLlevar = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLocal = new RadioButton();

            pnlResumen = new Panel();
            lblSubtotalTitulo = new Label();
            lblDescuentoTitulo = new Label();
            lblRecargoTitulo = new Label();
            lblTotalTitulo = new Label();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();

            pnlBotones = new Panel();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();

            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntrega.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();

            // ENCABEZADO
            pnlEncabezado.BackColor = Color.DarkRed;
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(890, 83);
            pnlEncabezado.TabIndex = 0;

            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Gainsboro;
            lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkRed;
            lblTitulo.Location = new Point(27, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "PIZZERÍA LA TOSCANA";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(27, 49);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Registro de pedidos";

            // DATOS DEL CLIENTE
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(textBox1);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(textBox2);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Location = new Point(12, 118);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(773, 125);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";

            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 34);
            lblNombre.Name = "lblNombre";
            lblNombre.Text = "Nombre completo:";

            textBox1.Location = new Point(159, 34);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(359, 27);
            textBox1.TabIndex = 0;

            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(18, 82);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Text = "Teléfono:";

            textBox2.Location = new Point(94, 79);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(430, 27);
            textBox2.TabIndex = 1;

            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(525, 82);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Text = "Cantidad:";

            nudCantidad.Location = new Point(603, 82);
            nudCantidad.Maximum = 50;
            nudCantidad.Minimum = 1;
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(150, 27);
            nudCantidad.TabIndex = 2;
            nudCantidad.Value = 1;

            // TAMAÑO
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Location = new Point(12, 263);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(250, 125);
            grpTamano.TabIndex = 2;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";

            rbPersonal.AutoSize = true;
            rbPersonal.Location = new Point(15, 36);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;

            rbMediana.AutoSize = true;
            rbMediana.Location = new Point(15, 66);
            rbMediana.Name = "rbMediana";
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;

            rbFamiliar.AutoSize = true;
            rbFamiliar.Location = new Point(15, 95);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;

            // EXTRAS
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Controls.Add(chkPepperoni);
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Location = new Point(268, 263);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(250, 125);
            grpExtras.TabIndex = 3;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";

            chkQueso.AutoSize = true;
            chkQueso.Location = new Point(6, 26);
            chkQueso.Name = "chkQueso";
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;

            chkPepperoni.AutoSize = true;
            chkPepperoni.Location = new Point(6, 56);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;

            chkVegetales.AutoSize = true;
            chkVegetales.Location = new Point(6, 86);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Text = "Vegetales";
            chkVegetales.UseVisualStyleBackColor = true;

            // ENTREGA
            grpEntrega.Controls.Add(rbLlevar);
            grpEntrega.Controls.Add(rbDomicilio);
            grpEntrega.Controls.Add(rbLocal);
            grpEntrega.Location = new Point(524, 263);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Size = new Size(250, 125);
            grpEntrega.TabIndex = 4;
            grpEntrega.TabStop = false;
            grpEntrega.Text = "Entrega";

            rbLlevar.AutoSize = true;
            rbLlevar.Location = new Point(15, 36);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;

            rbDomicilio.AutoSize = true;
            rbDomicilio.Location = new Point(15, 66);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;

            rbLocal.AutoSize = true;
            rbLocal.Location = new Point(15, 95);
            rbLocal.Name = "rbLocal";
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;

            // RESUMEN
            pnlResumen.BackColor = Color.FromArgb(255, 192, 192);
            pnlResumen.Controls.Add(lblSubtotalTitulo);
            pnlResumen.Controls.Add(lblDescuentoTitulo);
            pnlResumen.Controls.Add(lblRecargoTitulo);
            pnlResumen.Controls.Add(lblTotalTitulo);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Location = new Point(12, 420);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(860, 146);
            pnlResumen.TabIndex = 5;

            lblSubtotalTitulo.AutoSize = true;
            lblSubtotalTitulo.Location = new Point(18, 12);
            lblSubtotalTitulo.Name = "lblSubtotalTitulo";
            lblSubtotalTitulo.Text = "Subtotal:";

            lblDescuentoTitulo.AutoSize = true;
            lblDescuentoTitulo.Location = new Point(18, 44);
            lblDescuentoTitulo.Name = "lblDescuentoTitulo";
            lblDescuentoTitulo.Text = "Descuento:";

            lblRecargoTitulo.AutoSize = true;
            lblRecargoTitulo.Location = new Point(18, 77);
            lblRecargoTitulo.Name = "lblRecargoTitulo";
            lblRecargoTitulo.Text = "Recargo:";

            lblTotalTitulo.AutoSize = true;
            lblTotalTitulo.Location = new Point(185, 114);
            lblTotalTitulo.Name = "lblTotalTitulo";
            lblTotalTitulo.Text = "TOTAL A PAGAR:";

            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(108, 12);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Text = "RD$ 0.00";

            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(108, 44);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Text = "RD$ 0.00";

            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(108, 77);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Text = "RD$ 0.00";

            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(311, 114);
            lblTotal.Name = "lblTotal";
            lblTotal.Text = "RD$ 0.00";

            // BOTONES
            pnlBotones.BackColor = Color.White;
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Location = new Point(12, 572);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(860, 83);
            pnlBotones.TabIndex = 6;

            btnCalcular.Location = new Point(96, 27);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(110, 32);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;

            btnLimpiar.Location = new Point(311, 27);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 32);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;

            btnSalir.Location = new Point(577, 27);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(110, 32);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;

            // FORMULARIO
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 683);

            Controls.Add(grpCliente);
            Controls.Add(grpEntrega);
            Controls.Add(grpExtras);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Controls.Add(grpTamano);
            Controls.Add(pnlEncabezado);

            Name = "frmPedidos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "La Toscana - Pedidos";

            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();

            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();

            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();

            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();

            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();

            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();

            pnlBotones.ResumeLayout(false);

            ResumeLayout(false);
        }

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private GroupBox grpCliente;
        private Label lblNombre;
        private TextBox textBox1;
        private Label lblTelefono;
        private TextBox textBox2;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;

        private GroupBox grpTamano;
        private RadioButton rbPersonal;
        private RadioButton rbMediana;
        private RadioButton rbFamiliar;

        private GroupBox grpExtras;
        private CheckBox chkQueso;
        private CheckBox chkPepperoni;
        private CheckBox chkVegetales;

        private GroupBox grpEntrega;
        private RadioButton rbLlevar;
        private RadioButton rbDomicilio;
        private RadioButton rbLocal;

        private Panel pnlResumen;
        private Label lblSubtotalTitulo;
        private Label lblDescuentoTitulo;
        private Label lblRecargoTitulo;
        private Label lblTotalTitulo;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;

        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}

