using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppPracticaTCOM.Controladores
{
    internal class Compresor
    {
        private byte[] bytesArchivo;
        private string archivoComprimido;

        public Compresor(byte[] bytes) {

            bytesArchivo = bytes;
        }

        public void comprimir() {
            //Implementa código Huffman
        }
    }
}
