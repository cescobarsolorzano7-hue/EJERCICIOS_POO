using System;
using System.Collections.Generic;
using System.Text;

namespace EJERCICIOS_POO
{
    internal class Ejercicio12
    {

public class Program
    {
        public static void Caja()
        {
            // 1. Preguntamos cuántas veces se va a repetir el ciclo
            Console.WriteLine("¿Cuántos productos va a llevar?");
            int cantidadProductos = int.Parse(Console.ReadLine()!);

            // 2. Creamos nuestra "alcancía" donde iremos sumando el dinero.
            // Usamos 'double' por si los precios tienen decimales. 
            // Empieza en 0 porque aún no hemos cobrado nada.
            double totalAPagar = 0;

            Console.WriteLine("\n--- INICIANDO COBRO ---");

            // 3. EL CICLO FOR
            // Explicación: 
            // - int i = 1; -> Empezamos a contar desde el producto 1.
            // - i <= cantidadProductos; -> Repetir MIENTRAS 'i' sea menor o igual a la cantidad de productos.
            // - i++ -> Después de cada vuelta, súmale 1 a 'i' (para pasar al siguiente producto).
            for (int i = 1; i <= cantidadProductos; i++)
            {
                // La letra 'i' nos sirve para mostrar en qué producto vamos (1, 2, 3...)
                Console.WriteLine($"Ingrese el precio del producto #{i}:");
                double precio = double.Parse(Console.ReadLine()!);

                // 4. Sumamos el precio de este producto a nuestra alcancía
                totalAPagar = totalAPagar + precio;
            }

            // 5. Al terminar el ciclo, mostramos el gran total
            Console.WriteLine("\n========================");
            Console.WriteLine($"El total a pagar es: ${totalAPagar}");
            Console.WriteLine("========================");

            Console.ReadLine(); // Pausa para que no se cierre la pantalla
        }
    }
}
}
