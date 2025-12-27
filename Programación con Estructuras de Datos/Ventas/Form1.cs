using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ventas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            double[] ventas = new double[6];

            ventas[0] = double.Parse(txtEnero.Text);
            ventas[1] = double.Parse(txtFebrero.Text);
            ventas[2] = double.Parse(txtMarzo.Text);
            ventas[3] = double.Parse(txtAbril.Text);
            ventas[4] = double.Parse(txtMayo.Text);
            ventas[5] = double.Parse(txtJunio.Text);

            txtMayor.Text = ventas.Max().ToString();
            txtMenor.Text = ventas.Min().ToString();
        }
    }
}
