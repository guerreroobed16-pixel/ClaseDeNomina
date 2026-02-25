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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            claUapa uapa = new claUapa();

            uapa.Examen = Convert.ToDouble(txtExamen.Text);
            uapa.Plataforma = Convert.ToDouble(txtPlataforma.Text);
            uapa.ActitudesYValores = Convert.ToDouble(txtActitudes.Text);
            uapa.TrabajoFinal = Convert.ToDouble(txtTrabajoFinal.Text);

            txtNotaFinal.Text = uapa.calcularNota().ToString();
            txtResultado.Text = uapa.calcularResultado();
            txtLiteral.Text = uapa.calcularLiteral();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCalcular_Click_1(object sender, EventArgs e)
        {
            try
            {
                claUapa uapa = new claUapa();

                uapa.Examen = double.Parse(txtExamen.Text);
                uapa.Plataforma = double.Parse(txtPlataforma.Text);
                uapa.ActitudesYValores = double.Parse(txtActitudes.Text);
                uapa.TrabajoFinal = double.Parse(txtTrabajoFinal.Text);

                double notaFinal = uapa.calcularNota();

                txtNotaFinal.Text = notaFinal.ToString();
                txtResultado.Text = uapa.calcularResultado();
                txtLiteral.Text = uapa.calcularLiteral();
            }
            catch
            {
                MessageBox.Show(
                    "Por favor, ingrese solo números en todos los campos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}