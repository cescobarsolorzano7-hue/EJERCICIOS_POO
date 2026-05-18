using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio_2
    {
        public static void Ejecucion()
        {
            Console.WriteLine("¿Cual es su nombre?");
            string nombre = (Console.ReadLine()!);

            Console.WriteLine("Cual es su edad");
            int edad = int.Parse(Console.ReadLine()!);

            if (edad <= 12)
            {
                Console.WriteLine($"{nombre} es un niño");
            }

            else if (edad <= 18)
            {
                Console.WriteLine($"{nombre} es un adolescente");
            }
            else
            {
                Console.WriteLine($"{nombre} es un adulto");
            }
            
        }
       
    }
}
