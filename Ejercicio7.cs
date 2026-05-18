using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio7
    {
        public static void Sale()
        {
            string usuarioCorrecto = "Admin";
            string contraseñaCorrecta = "1234";
            
            Console.WriteLine("Bienvenido ingrese usuario y contrseña");
            Console.WriteLine("Primero ingrese usuario");
            string usuarioLogin = (Console.ReadLine()!);

            Console.WriteLine("Ingrese la contraseña");
            string constraseñaLogin = (Console.ReadLine()!);

            bool credencialesCorrectas = (usuarioCorrecto == usuarioLogin && contraseñaCorrecta == constraseñaLogin);

            if (credencialesCorrectas == true)
            {
                Console.WriteLine("Acceso concedido");
            }

            else
            {
                Console.WriteLine("Acceso denegado");
            }

        }
    }
}
