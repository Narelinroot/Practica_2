using System.Globalization;

namespace FitZona_Narelin_Vittini
{
    public partial class Form1 : Form
        {
        private const decimal PrecioBasico = 1200m;
        private const decimal PrecioEstandar = 1800m;
        private const decimal PrecioPremium = 2500m;
        private const decimal PrecioEntrenador = 1000m;
        private const decimal PrecioCasillero = 300m;
        private const decimal PrecioSpinning = 500m;

        public Form1()
            {
            InitializeComponent();
            ActualizarEstadoServicios();
            RestablecerResultados();
            }

        private void Plan_CheckedChanged(object? sender, EventArgs e)
            {
            ActualizarEstadoServicios();
            }

        private void ActualizarEstadoServicios()
            {
            bool hayPlanSeleccionado = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
            grpServicios.Enabled = hayPlanSeleccionado;

            if (!hayPlanSeleccionado)
                {
                chkEntrenador.Checked = false;
                chkCasillero.Checked = false;
                chkSpinning.Checked = false;
                }
            }

        private void btnCalcular_Click(object? sender, EventArgs e)
            {
            pnlResumen.Visible = false;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                {
                MessageBox.Show("Debe introducir el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
                }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
                {
                MessageBox.Show("Debe introducir el teléfono del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
                }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
                {
                MessageBox.Show("Debe seleccionar un plan.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
                {
                MessageBox.Show("Debe seleccionar una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                }

            decimal precioPlan = rbBasico.Checked ? PrecioBasico : rbEstandar.Checked ? PrecioEstandar : PrecioPremium;
            decimal servicios = 0m;

            if (chkEntrenador.Checked)
                servicios += PrecioEntrenador;
            if (chkCasillero.Checked)
                servicios += PrecioCasillero;
            if (chkSpinning.Checked)
                servicios += PrecioSpinning;

            decimal subtotal = precioPlan + servicios;
            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = FormatearMoneda(subtotal);
            lblDescuento.Text = FormatearMoneda(descuento);
            lblRecargo.Text = FormatearMoneda(recargo);
            lblTotal.Text = FormatearMoneda(total);
            pnlResumen.Visible = true;
            }

        private void btnLimpiar_Click(object? sender, EventArgs e)
            {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = nudEdad.Minimum;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;
            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            ActualizarEstadoServicios();

            pnlResumen.Visible = false;
            RestablecerResultados();
            txtNombre.Focus();
            }

        private void btnSalir_Click(object? sender, EventArgs e)
            {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
            }

        private void RestablecerResultados()
            {
            lblSubtotal.Text = FormatearMoneda(0m);
            lblDescuento.Text = FormatearMoneda(0m);
            lblRecargo.Text = FormatearMoneda(0m);
            lblTotal.Text = FormatearMoneda(0m);
            }

        private static string FormatearMoneda(decimal importe)
            {
            return $"RD$ {importe.ToString("N2", CultureInfo.InvariantCulture)}";
            }

        private void lblSubtitulo_Click(object sender, EventArgs e)
            {

            }

        private void pnlResumen_Paint(object sender, PaintEventArgs e)
            {

            }

        private void grpServicios_Enter(object sender, EventArgs e)
            {

            }
        }
    }
