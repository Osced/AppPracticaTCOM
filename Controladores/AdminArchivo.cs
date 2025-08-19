using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppPracticaTCOM.Controladores
{
    internal class AdminArchivo
    {   
        //Atributos
        private string nombreArchivo;
        private byte[] bytesArchivo;

        public AdminArchivo(string archivoSeleccionado) { 
                
            nombreArchivo = archivoSeleccionado;
        }
        public byte [] leerBytes() {
            //Lógica para leer bytes de un archivo
            bytesArchivo = File.ReadAllBytes(nombreArchivo);
            return bytesArchivo;
        }

        public void crearArchivo() {
            //Lógica para crear archivos nuevos
        }
    }
}
