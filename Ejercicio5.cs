using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    public class Ejercicio5
    {
        public static void salio()
        {
            Console.WriteLine("Bienvenido estudiante, vamos a calcular su nota");
            Console.WriteLine("Ingrese su prima nota");
            double nota1 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese su segunda nota");
            double nota2 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese su tercera nota");
            double nota3 = double.Parse(Console.ReadLine()!);

            double promedio = (nota1 + nota2 + nota3) /3;
            Console.WriteLine($"Su nota final es: {promedio:F1}");

        }
    }
}
