using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppPracticaTCOM.Controladores
{
    internal class Analizador
    {
        private byte[] bytesArchivo;
        private bool encontrado = false;

        public Analizador(byte[] bytes) { 
        
            bytesArchivo= bytes;
        }

        public bool analizar() {
            //implementar AF
            return encontrado;
        }
    }
}
