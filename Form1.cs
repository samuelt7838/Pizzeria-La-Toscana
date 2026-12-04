
using System;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pizzería_La_Toscana
{
    public partial class frmPedidos : Form
    {
        public frmPedidos()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            rbPersonal.CheckedChanged += Tamano_CheckedChanged;
            rbMediana.CheckedChanged += Tamano_CheckedChanged;
            rbFamiliar.CheckedChanged += Tamano_CheckedChanged;
        }

        private bool HayTamanoSeleccionado()
        {
            return rbPersonal.Checked ||
                   rbMediana.Checked ||
                   rbFamiliar.Checked;
        }

        private void Tamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = HayTamanoSeleccionado();
        }

        private decimal ObtenerPrecioTamano()
        {
            if (rbPersonal.Checked) return 250m;
            if (rbMediana.Checked) return 450m;
            if (rbFamiliar.Checked) return 700m;

            return 0m;
        }

        private decimal ObtenerPrecioExtras()
        {
            decimal extras = 0m;

            if (chkQueso.Checked) extras += 80m;
            if (chkPepperoni.Checked) extras += 100m;
            if (chkVegetales.Checked) extras += 60m;

            return extras;
        }

        private string FormatearDinero(decimal cantidad)
        {
            return "RD$ " + cantidad.ToString(
                "N2",
                CultureInfo.GetCultureInfo("en-US"));
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el nombre del cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Debe ingresar el teléfono del cliente.",
                    "Dato requerido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox2.Focus();
                return;
            }

            if (!HayTamanoSeleccionado())
            {
                MessageBox.Show(
                    "Debe seleccionar el tamaño de la pizza.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!rbLlevar.Checked &&
                !rbDomicilio.Checked &&
                !rbLocal.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar el tipo de entrega.",
                    "Selección requerida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal cantidad = nudCantidad.Value;

            decimal subtotal =
                (ObtenerPrecioTamano() + ObtenerPrecioExtras())
                * cantidad;

            decimal descuento = 0m;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * 0.05m;
            }

            decimal recargo = 0m;

            if (rbDomicilio.Checked)
            {
                recargo = 150m;
            }

            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatearDinero(subtotal);
            lblDescuento.Text = FormatearDinero(descuento);
            lblRecargo.Text = FormatearDinero(recargo);
            lblTotal.Text = FormatearDinero(total);

            pnlResumen.Visible = true;

            MessageBox.Show(
                "Pedido calculado correctamente.",
                "La Toscana",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            grpExtras.Enabled = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

            pnlResumen.Visible = false;

            textBox1.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
