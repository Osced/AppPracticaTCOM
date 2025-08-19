using AppPracticaTCOM.Controladores;

namespace AppPracticaTCOM
{
    public partial class Ventana : Form
    {
        private byte[] bytes = null;
        public Ventana()
        {
            InitializeComponent();
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            
            //Crea un explorador de archivos
            OpenFileDialog explorador = new OpenFileDialog();
            
            //Muestra en pantalla el contenido del explorador
            explorador.ShowDialog();

            //Mustra la ruta del archivo seleccionado

            string nombre = "";
            nombre= explorador.FileName;

            if (nombre != "")
            {
                //Crea adminArchivo para obtener Bytes
                AdminArchivo admin = new AdminArchivo(nombre);
                bytes = admin.leerBytes();

                //Mostrar los bytes del archivo en pantalla
                textBoxRuta.Text = nombre;
                string cadenaBytes = "";
                for (int i = 0; i < bytes.Length; i++)
                {
                    cadenaBytes += bytes[i] + " ";
                }
                richTextBoxBytes.Text = cadenaBytes;

                buttonAnalisis.Enabled= true;
                buttonComprimir.Enabled= true;

            }
            else
            {
                MessageBox.Show("Debe seleccionar un archivo!!");
            }
        }

        private void buttonAnalisis_Click(object sender, EventArgs e)
        {
            Analizador analizador = new Analizador(bytes);

        }

        private void buttonComprimir_Click(object sender, EventArgs e)
        {
            Compresor compresor = new Compresor(bytes);
        }
    }
}