using FileManagerClass;
using System;

namespace FileManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Binary mayores = new Binary("MAYORES.BIN");
            //Binary menores = new Binary("MENORES.BIN");

            //mayores.borrarArchivo();
            //menores.borrarArchivo();

            //Random rd = new Random();

            //int randNum = rd.Next(501);

            //Console.WriteLine("El numero random es: " + randNum);
            //for (int i = 0; i < 100; i++)
            //{
            //    int numeroRandom = rd.Next(501);

            //    if (numeroRandom >= randNum) mayores.Escribir(numeroRandom);
            //    else menores.Escribir(numeroRandom);
            //}
            //int contador = 0;
            //Console.WriteLine("MAYORES: ");
            ////fileMayores.cambiarLectura();
            //foreach (var item in mayores.ReadAllInt())
            //{
            //    Console.WriteLine(item);
            //    contador++;
            //}

            ////fileMenores.cambiarLectura();
            //Console.WriteLine("MENORES: ");
            //foreach (var item in menores.ReadAllInt())
            //{
            //    Console.WriteLine(item);
            //}

            //mayores.borrarArchivo();
            //menores.borrarArchivo();

            //string[] a = { "ads", "aslkd" };
            //Csv alumnos = new Csv(@"alumnos.csv");
            //alumnos.EscribirLinea("Porfa;7,8;7,1;6,0");
            //alumnos.EscribirColumna("Epico");
            //alumnos.EscribirColumna("9,6");
            //alumnos.EscribirColumna("9,0");
            //alumnos.Escribir("9,0");

            //for (int i = 0; i < 2; i++)
            //{
            //    double suma = 0;
            //    string[] fila = alumnos.leerFilaCsv();
            //    Console.WriteLine(fila[0]);
            //    Console.WriteLine(fila[1]);
            //    Console.Write("El alumno " + fila[0] + ", notas: ");
            //    for (int j = 1; j < fila.Length; j++)
            //    {
            //        Console.Write(fila[j] + "; ");
            //        suma += Convert.ToDouble(fila[j]);
            //    }
            //    Console.Write("media: " + (suma / (fila.Length - 1)));
            //    Console.WriteLine();
            //}
            //alumnos.borrarArchivo();


            Character character = new Character("alumnos.txt");
            character.EscribirLinea("hola");
            character.EscribirLinea("hi");
            character.EscribirLinea("yo");

            Console.WriteLine(character.NumFilas);

            foreach (var item in character.readAllLines())
            {
                Console.WriteLine(item);
            }

            character.irFinalArchivo();
            character.EscribirLinea("dlañfjsd");

            foreach (var item in character.readAllLines())
            {
                Console.WriteLine(item);
            }
            Console.WriteLine(character.NumFilas);

            character.cerrar();
            character.borrarArchivo();
        }
    }
}
