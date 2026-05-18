using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio10
    {
        public static void starter()
        {
            int sumatoria = 0;
            int numeroIngresado;

            Console.WriteLine("Bienevenido a la suma en cadena");
            do
            {

                Console.WriteLine("Ingrese un numero (cero para terminar)");
                numeroIngresado = int.Parse(Console.ReadLine()!);
                
                sumatoria = numeroIngresado + sumatoria++;
            }
            
            while (numeroIngresado != 0);
            {
                Console.WriteLine($"\nEl resultado es {sumatoria}");
            }
             

        }
    }
}
