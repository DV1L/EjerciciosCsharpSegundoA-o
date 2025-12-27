using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clase_030924
{
    public partial class Form1 : Form
    {
        Stack<Transacción> PilaTransacciones = new Stack<Transacción>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            //Instanciar un objeto de tipo transacción
            Transacción transacción = new Transacción();

            //Asignar a las propiedades del objeto lo que el usuario escribe en las cajas de texto
            transacción.Nombre = txtNombre.Text;
            transacción.Tipo= txtTipo.Text;
            transacción.Monto = double.Parse(txtMonto.Text);

            PilaTransacciones.Push(transacción);

            MessageBox.Show("Se ha agregado la transacción correctamente");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (PilaTransacciones.Count == 0)
            {
                MessageBox.Show("No hay ninguna transacción para mostrar");
            }
            else
            {
            lblSalida.Text = PilaTransacciones.Peek().Nombre;
            lblSalida.Text += "\n" + PilaTransacciones.Peek().Tipo;
            lblSalida.Text += "\n" + PilaTransacciones.Peek().Monto.ToString();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (PilaTransacciones.Count == 0)
            {
                MessageBox.Show("No hay transacciones para eliminar.");
            }
            else
            {
                lblSalida.Text = "Se ha eliminado la transacción:  " + PilaTransacciones.Pop().Nombre;
            }
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            lblSalida.Text ="Hay un total de: " + PilaTransacciones.Count.ToString() + " transacciones.";
        }
    }
}
