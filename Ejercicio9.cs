using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio9
    {
        public static void Ciclo()
        {
            Console.WriteLine(" Bienvenido a las tablas de multiplicar");
            Console.WriteLine("¿Que numero quieres multiplicar?");
            int numero = int.Parse(Console.ReadLine()!);

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
            Console.WriteLine($"\nTabla terminada");
        }
    }
}
