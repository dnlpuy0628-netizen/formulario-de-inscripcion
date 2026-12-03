using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practica_GYM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {

            const int basico = 1200;
            const int estandar = 1800;
            const int Premiun = 2500;
            const int Entrenador = 1000;
            const int casillero = 300;
            const int spinnig = 500;
            decimal subtotal = 0;

            //RADIO BUTTONS DEL PLAN
            if (rbtnBasico.Checked)
            { subtotal += basico; }
            else if (rbtnEstandar.Checked)
            {
                subtotal += estandar;
            }
            else if (rbtnPremiun.Checked)
            {
                subtotal += Premiun;
            }
            
            //CHECKBOX DEL SERVICIO
            if (chkEntrenador.Checked)
            {
                subtotal += Entrenador;
            }
            if (chkCasillero.Checked)
            {
                subtotal += casillero;
            }

            if (chkSpinning.Checked)
            {
                subtotal += spinnig;
            }

            decimal recargo = 0;
            decimal descuento = 0;

            //RADIO BUTTONS DEL PAGO
            if (rbtnEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbtnTarjeta.Checked)
            {
                descuento = subtotal * 0.03m;
            }

            decimal total = subtotal - descuento - recargo;
            lblDescuento.Text = descuento.ToString();
            lblRecargo.Text = recargo.ToString();
            lblSubtotal.Text = subtotal.ToString();
            lblTotal.Text = total.ToString();
            
        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            //LIMPIAR DATOS
            txtNombre.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            //LIMPIAR CUENTAS
            lblTotal.Text = string.Empty;
            lblSubtotal.Text = string.Empty;
            lblRecargo.Text = string.Empty;
            lblDescuento.Text= string.Empty;
            //LIMPIAR PLAN
            rbtnPremiun.Checked = false;
            rbtnBasico.Checked = false;
            rbtnEstandar.Checked = false;
            //LIMPIAR METODOS DE PAGO
            rbtnEfectivo.Checked = false;
            rbtnTarjeta.Checked = false;
            rbtnTransferencia.Checked = false;
            //LIMPIAR SERVICIOS
            chkCasillero.Checked = false;
            chkEntrenador.Checked = false;
            chkSpinning.Checked = false;
           
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtNombre_Validating(object sender, CancelEventArgs e)
        {
            if (txtNombre.Text == "")
            {
                errorProviderNombre.SetError(this.txtNombre, "ES NECESARIO UN NOMBRE Y SIN NUMEROS");
            }
            else
            {
                errorProviderNombre.SetError(this.txtNombre, "");
            }
        }

        private void txtTelefono_Validating(object sender, CancelEventArgs e)
        {
            if (txtTelefono.Text == "")
            {
                errorProviderTelefono.SetError(this.txtTelefono, "ES NECESARIO UN NUMERO DE TELEFONO");
            }
            else
            {
                errorProviderTelefono.SetError(this.txtTelefono, "");
            }
        }
    }
}
