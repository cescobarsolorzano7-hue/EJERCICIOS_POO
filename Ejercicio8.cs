using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio8
    {
        public static void delete()
        {
            string usuarioCorrecto = "Admin";
            string contraseñaCorrecta = "1234";

            int intentos = 0;
            bool accesoConcedido = false;

            Console.WriteLine("Bienvenido al equipo");

            while (intentos < 3 && accesoConcedido == false)
            {
                Console.WriteLine($"\nIntentos {intentos + 1} de 3 para ingresar al sistema");

                Console.WriteLine("Ingrese el usuario");
                string usuarioLogin = (Console.ReadLine()!);

                Console.WriteLine("Ingrese la contraseña");
                string contraseLogin = (Console.ReadLine()!);

                if (usuarioLogin == usuarioCorrecto && contraseLogin == contraseñaCorrecta)
                {
                    accesoConcedido=true;
                }
                else 
                {
                    intentos++;
                    Console.WriteLine("El usuario o contraseña estan incorrectos");
                }
            }
            if (accesoConcedido == true)
            {
                Console.WriteLine("Bienvenido al sistema, su acceso es concedido");
            }
            else 
            {
                Console.WriteLine("El sistema bloqueado por el limite de intentos");
            }
        }
    }
}
