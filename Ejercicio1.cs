namespace EJERCICIOS_POO
{
    public class Ejercicio1
    {

        public static void Prueba()
        {
            Console.WriteLine("Ingrese el primer numero a sumar");
            int numero1 = int.Parse(Console.ReadLine()!);

            Console.WriteLine("Ingrese el segundo numero a sumar");
            int numero2 = int.Parse(Console.ReadLine()!);

            int suma = numero1 + numero2;

            Console.WriteLine("La suma es" + suma);
        }

    }
}
