using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace frmReservas
{
    public partial class Form1 : Form
    {
        private int contadorReservas;
        private decimal acumuladorIngresos;
        private static readonly CultureInfo CulturaDominicana = CultureInfo.GetCultureInfo("es-DO");

        public Form1()
        {
            InitializeComponent();

            cboTipo.Items.AddRange(new object[]
            {
                "Sencilla",
                "Doble",
                "Suite"
            });

            btnRegistrar.Click += btnRegistrar_Click;
            btnReserva.Click += btnReserva_Click;
            btnSalir.Click += btnSalir_Click;

            txtHabitacion.KeyPress += SoloNumeros_KeyPress;
            txtNoches.KeyPress += SoloNumeros_KeyPress;
            txtTelefono.KeyPress += Telefono_KeyPress;

            lblReservas.Text = "0";
            lblIngresos.Text = FormatearPesos(0);
            lblImporte.Text = FormatearPesos(0);
            lblItbis.Text = FormatearPesos(0);
            lblTotal.Text = FormatearPesos(0);
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los mensajes de validación.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            int noches = int.Parse(txtNoches.Text.Trim());

            if (noches > 15)
            {
                DialogResult autorizacion = MessageBox.Show(
                    "La estadía es de más de 15 noches y requiere confirmación de gerencia.\n¿Desea continuar?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (autorizacion != DialogResult.Yes)
                    return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Confirma el registro de esta reserva?",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes)
                return;

            decimal tarifa = ObtenerTarifa();
            decimal importe = tarifa * noches;

            if (noches >= 5)
                importe *= 0.90m;

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            lblImporte.Text = FormatearPesos(importe);
            lblItbis.Text = FormatearPesos(itbis);
            lblTotal.Text = FormatearPesos(total);

            contadorReservas++;
            acumuladorIngresos += total;

            lblReservas.Text = contadorReservas.ToString();
            lblIngresos.Text = FormatearPesos(acumuladorIngresos);

            MessageBox.Show(
                $"Reserva registrada correctamente.\nHabitación: {txtHabitacion.Text.Trim()}\nTotal: {FormatearPesos(total)}",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            btnRegistrar.Enabled = false;
        }

        private void btnReserva_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        private bool ValidarCampos()
        {
            bool valido = true;
            errorProvider1.Clear();

            string huesped = txtHuesped.Text.Trim();

            if (string.IsNullOrWhiteSpace(huesped) ||
                huesped.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(
                    txtHuesped,
                    "Ingrese el nombre del huésped, solamente con letras y espacios.");

                valido = false;
            }

            string telefono = txtTelefono.Text.Replace("-", "").Trim();

            if (telefono.Length != 10 || !telefono.All(char.IsDigit))
            {
                errorProvider1.SetError(
                    txtTelefono,
                    "El teléfono debe contener exactamente 10 dígitos.");

                valido = false;
            }

            if (!int.TryParse(txtHabitacion.Text.Trim(), out int habitacion) ||
                habitacion < 101 ||
                habitacion > 120)
            {
                errorProvider1.SetError(
                    txtHabitacion,
                    "La habitación debe estar entre 101 y 120.");

                valido = false;
            }

            if (cboTipo.SelectedIndex < 0)
            {
                errorProvider1.SetError(
                    cboTipo,
                    "Seleccione un tipo de habitación.");

                valido = false;
            }

            if (!int.TryParse(txtNoches.Text.Trim(), out int noches) ||
                noches < 1 ||
                noches > 30)
            {
                errorProvider1.SetError(
                    txtNoches,
                    "Las noches deben ser un número entero entre 1 y 30.");

                valido = false;
            }

            return valido;
        }

        private decimal ObtenerTarifa()
        {
            return cboTipo.SelectedIndex switch
            {
                0 => 2000m,
                1 => 3200m,
                2 => 5500m,
                _ => 0m
            };
        }

        private void LimpiarCampos()
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();
            cboTipo.SelectedIndex = -1;

            lblImporte.Text = FormatearPesos(0);
            lblItbis.Text = FormatearPesos(0);
            lblTotal.Text = FormatearPesos(0);

            errorProvider1.Clear();
        }

        private static string FormatearPesos(decimal importe)
        {
            return importe.ToString("C2", CulturaDominicana);
        }

        private static void SoloNumeros_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private static void Telefono_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }
    }
}