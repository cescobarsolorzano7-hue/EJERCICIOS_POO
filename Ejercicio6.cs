using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio6
    {
        public static void Caso6()
        {
            Console.WriteLine("Bienvenido, escoja su operacion");
            Console.WriteLine("Ingrese su primer numero");
            int numero1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese su segundo numero");
            int numero2 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese su opcion para la operacion ");
            Console.WriteLine("1.Suma  2.Resta  3.Multiplicacion  4.Division");
            
           int opcionElegida = int.Parse(Console.ReadLine()!);

            if (opcionElegida == 1)
            {
                Console.WriteLine($"la operacion sera suma y {numero1 + numero2}");
            }
            else if (opcionElegida == 2)
            {
                Console.WriteLine($"La operacion sera resta y {numero1 - numero2}");
            }
            else if (opcionElegida == 3)
            {
                Console.WriteLine($"La operacion sera multiplicacion y {numero1 * numero2}");
            }
            else if (opcionElegida == 4)
            {
                Console.WriteLine($"La operacion sera division y {numero1 / numero2}");
            }
            




        }
    }
}
