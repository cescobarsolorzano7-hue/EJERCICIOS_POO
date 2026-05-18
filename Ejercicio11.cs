using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio11
    {
        public static void Base()
        {
           
            int opcion;

            do
            {
                Console.WriteLine("Bienvenido al menu de operaciones");
                Console.WriteLine("Cuenta con 4 operaciones");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Salir");
                
                Console.WriteLine("Ingrese su opcion a marcar");
                opcion = int.Parse(Console.ReadLine()!);

                if (opcion == 4)
                {
                   Console.WriteLine("Saliendo del programa, hasta luego"); 
                }

                else if (opcion >= 1 && opcion <=3)
                {
                   Console.WriteLine("Ingrese su primer numero a operar");
                   int numero1 = int.Parse(Console.ReadLine()!);

                   Console.WriteLine("Ingrese su segundo numero a operar");
                   int numero2 = int.Parse(Console.ReadLine()!);

                    if (opcion == 1)
                    {
                        Console.WriteLine($"\nEl resultado de la operacion es {numero1 + numero2}");
                    }
                    
                    else if (opcion == 2)
                    {
                        Console.WriteLine($"\nEl resultado de la operacion es {numero1 - numero2}");
                    }

                    else if(opcion == 3)
                    {
                        Console.WriteLine($"\nEl resultado de la operacion es {numero1 * numero2}");
                    }

                }

                else
                {
                    Console.WriteLine(" La opcion es invalida, intente de nuevo");
                }
            }
            
            while ( opcion != 4 );
            

            
          
            
        }
    }
}
