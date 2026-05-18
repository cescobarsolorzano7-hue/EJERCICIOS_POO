using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio4
    {
        public static void dos()
        { 
            Console.WriteLine("Determinemos si es un numero par o impar");
            Console.WriteLine("Ingrese su numero");
            int numero = int.Parse(Console.ReadLine()!);

            if (numero % 2 == 0)
            {
                Console.WriteLine("El numero es par");
            }
            else
            {
                Console.WriteLine("El numero es impar");
            }
        
        }



    }
}
