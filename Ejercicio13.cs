using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio13
    {
        public static void Main()
        {
            Console.WriteLine("Bienvenido(a) a la calculadora de calificaciones");

            Console.WriteLine("Ingrese el numero de calificaciones que va a registrar");
            int numCalificaciones = int.Parse(Console.ReadLine()!);
            
            double sumaCalificaciones = 0;
            
            Console.WriteLine($"\n----- INICIANDO CALCULADORA-----");
            
            for (int i = 1; i <= numCalificaciones; i++)
            {
                Console.WriteLine($"Ingrese la calificación #{i}");
                double calificacion = double.Parse(Console.ReadLine()!);

                sumaCalificaciones = sumaCalificaciones + calificacion;

            }
                double totalCalificaciones = sumaCalificaciones / numCalificaciones;
                Console.WriteLine($"La calificación promedio es: {totalCalificaciones:F1}");

            Console.ReadLine();
        }
    }
}
