namespace Clase_10_09_24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Queue<string> ColaVehículos = new Queue<string>();

        private void button1_Click(object sender, EventArgs e)
        {
            DetallesVehículo detalles = new DetallesVehículo();
            
            detalles.Matrícula = txtMatrícula.Text;
            detalles.TipoReparación = txtTipo.Text;

            


            MessageBox.Show("Se ha añadido un vehículo a la cola.");
        }
    }
}
