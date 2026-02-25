using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClaseDeNomina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                claNomina nomina = new claNomina();

                nomina.SueldoBruto = Convert.ToDouble(txtSueldoBruto.Text);

                txtAfp.Text = nomina.CalcularAfp().ToString("N2");
                txtArs.Text = nomina.CalcularArs().ToString("N2");
                txtIsr.Text = nomina.CalcularIsr().ToString("N2");
                txtTotalDesc.Text = nomina.TotalDescuento().ToString("N2");
                txtSueldoNeto.Text = nomina.SueldoNeto().ToString("N2");
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Por favor ingrese un sueldo válido.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtSueldoBruto.Clear();
            txtAfp.Clear();
            txtArs.Clear();
            txtIsr.Clear();
            txtTotalDesc.Clear();
            txtSueldoNeto.Clear();

            txtSueldoBruto.Focus();
        }
    }
}











