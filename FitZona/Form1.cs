
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FitZonaAlbert_Carty
{
    public partial class frmGym : Form
    {
        public frmGym()
        {
            InitializeComponent();

             grpServicios.Enabled = false;
            pnlResumen.Visible = false;

             nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 18;

             btnCalcular.Text = "Calcular";

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

             rbBasico.CheckedChanged += rbPlan_CheckedChanged;
            rbEstandar.CheckedChanged += rbPlan_CheckedChanged;
            rbPremium.CheckedChanged += rbPlan_CheckedChanged;

             lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";
        }

         private void rbPlan_CheckedChanged(object sender, EventArgs e)
        {
            grpServicios.Enabled =
                rbBasico.Checked ||
                rbEstandar.Checked ||
                rbPremium.Checked;
        }

         private void btnCalcular_Click(object sender, EventArgs e)
        {
             errorProvider1.SetError(txtNombre, "");
            errorProvider1.SetError(txtTelefono, "");
            errorProvider1.SetError(grpPlan, "");
            errorProvider1.SetError(grpPago, "");

             if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                errorProvider1.SetError(
                    txtNombre,
                    "Ingrese el nombre del cliente.");

                txtNombre.Focus();
                return;
            }

             if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                errorProvider1.SetError(
                    txtTelefono,
                    "Ingrese el telefono del cliente.");

                txtTelefono.Focus();
                return;
            }

             if (!rbBasico.Checked &&
                !rbEstandar.Checked &&
                !rbPremium.Checked)
            {
                errorProvider1.SetError(
                    grpPlan,
                    "Debe seleccionar un plan.");

                return;
            }

             if (!rbEfectivo.Checked &&
                !rbTarjeta.Checked &&
                !rbTransferencia.Checked)
            {
                errorProvider1.SetError(
                    grpPago,
                    "Debe seleccionar una forma de pago.");

                return;
            }

             decimal plan = 0;

            if (rbBasico.Checked)
            {
                plan = 1200;
            }
            else if (rbEstandar.Checked)
            {
                plan = 1800;
            }
            else if (rbPremium.Checked)
            {
                plan = 2500;
            }

             decimal servicios = 0;

            if (chkEntrenador.Checked)
            {
                servicios += 1000;
            }

            if (chkCasillero.Checked)
            {
                servicios += 300;
            }

            if (chkSpinning.Checked)
            {
                servicios += 500;
            }

             decimal subtotal = plan + servicios;

             decimal descuento = 0;
            decimal recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

             decimal total = subtotal - descuento + recargo;

             lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

             pnlResumen.Visible = true;
            pnlResumen.BringToFront();
        }

         private void btnLimpiar_Click(object sender, EventArgs e)
        {
             txtNombre.Clear();
            txtTelefono.Clear();

            nudEdad.Value = 18;

             rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

             chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

              rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

             grpServicios.Enabled = false;

             errorProvider1.Clear();

             lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "RD$ 0.00";

             pnlResumen.Visible = false;

            txtNombre.Focus();
        }

         private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de que desea salir del programa?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }

         
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
        }
    }
}
