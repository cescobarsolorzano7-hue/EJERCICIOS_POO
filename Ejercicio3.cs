using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio3
    {
        public static void Probando()
        {
            Console.WriteLine("Bienvenido vamos a comparar dos numeros");
            Console.WriteLine("Ingrese su primer numero");
            int numero1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese su segundo numero");
            int numero2 = int.Parse(Console.ReadLine()!);

            if (numero1 > numero2)
            {
                Console.WriteLine("El primer numero es mayor");
            }
            else if (numero2 > numero1)
            {
                Console.WriteLine("El segundo numero es mayor");
            }
            else
            {
                Console.WriteLine("Los dos numeros son iguales");
            }
        }
            
    }
}
