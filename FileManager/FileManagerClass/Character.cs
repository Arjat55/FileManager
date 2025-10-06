using System;
using System.IO;

namespace FileManagerClass
{
    internal class Character : FileManager
    {
        protected StreamWriter sw;
        protected StreamReader sr;
        private int numFilas = -1;

        public int NumFilas { 
            get
            {
                if (numFilas == -1 || estado.Equals(Estado.ESCRIBIENDO)) return contarFilas();
                else return numFilas;
            }
            set{return;} }

        public Character(string ruta) : base(ruta) 
        {
            sr = new StreamReader(fs);
        }

        public override void abrir()
        {
            fs = new FileStream(ruta, FileMode.OpenOrCreate, FileAccess.ReadWrite);

            switch (estado)
            {
                case Estado.ESCRIBIENDO:
                    sw = new StreamWriter(fs);
                    break;

                case Estado.LEYENDO:
                    sr = new StreamReader(fs);
                    break;
            }
        }

        public override void cerrar()
        {
            switch (estado)
            {
                case Estado.ESCRIBIENDO:
                    sw.Close();
                    break;

                case Estado.LEYENDO:
                    sr.Close();
                    break;
            }

            fs.Close();
        }

        public int contarFilas()
        {
            if (!estado.Equals(Estado.LEYENDO)) cambiarEstado();

            reabrir();

            int contador = 0;

            while (sr.ReadLine() != null) contador++;

            reabrir();

            numFilas = contador;

            return contador;
        }

        public string leerLinea()
        {
            if (!estado.Equals(Estado.LEYENDO)) cambiarEstado();

            return sr.ReadLine();
        }

        public string[] readAllLines()
        {
            int longitud = contarFilas();

            string[] lines = new string[longitud];

            for (int i = 0; i < longitud; i++)
            {
                lines[i] = leerLinea();
            }

            return lines;
        }

        public void cambiarLinea()
        {
            if (!estado.Equals(Estado.ESCRIBIENDO)) cambiarEstado();

            sw.Write("\n");
        }

        public void EscribirLinea(string linea)
        {
            if (!estado.Equals(Estado.ESCRIBIENDO)) cambiarEstado();

            sw.WriteLine(linea);
        }

        public void Escribir(string texto)
        {
            if (!estado.Equals(Estado.ESCRIBIENDO)) cambiarEstado();

            sw.Write(texto);
        }
    }
}