using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio_antes_10
    {
        public static void Explicacion()
        {
            // 1. Creamos la variable AFUERA del ciclo para que todo el programa la reconozca
            int numeroIngresado;

            // 2. Empieza el ciclo con la palabra 'do' (hacer)
            do
            {
                // Esto se va a ejecutar inmediatamente, sin evaluar ninguna regla todavía
                Console.WriteLine("Por favor, ingresa un número que sea MAYOR a cero:");
                numeroIngresado = int.Parse(Console.ReadLine()!);

                if (numeroIngresado <= 0)
                {
                    Console.WriteLine("❌ ¡Ese número no me sirve! Intenta de nuevo.\n");
                }

            }
            // 3. Al final de la llave, evaluamos: "Mientras el número sea menor o igual a cero, repite el 'do'"
            while (numeroIngresado <= 0);

            // 4. Si llegamos aquí, es porque el número por fin fue mayor a cero y el ciclo se rompió
            Console.WriteLine($"\n✅ ¡Excelente! El número {numeroIngresado} sí es válido.");
        }
    }
}
