using System;

namespace Burbuja
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Programa de Ordenamiento por Método Burbuja");
            Console.WriteLine("¿Cuántos números va a ingresar?");
            int cantNo = Int32.Parse(Console.ReadLine());
            int[] numeros = new int[cantNo];
            for (int i = 0; i < cantNo; i++)
            {
                Console.WriteLine("Ingrese el número en la posición " + i + ":");
                numeros[i] = Int32.Parse(Console.ReadLine());
            }
            Console.WriteLine("Números ingresados:");
            for (int i = 0; i < cantNo; i++)
            {
                Console.WriteLine("Posición " + i + " - Número: " + numeros[i]);
            }

            OrdenarBurbuja(numeros);

            Console.WriteLine("Números ordenados:");
            for (int i = 0; i < cantNo; i++)
            {
                Console.WriteLine("Posición " + i + " - Número: " + numeros[i]);
            }
        }

        static void OrdenarBurbuja(int[] arreglo)
        {
            int n = arreglo.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arreglo[j] > arreglo[j + 1])
                    {
                        int temp = arreglo[j];
                        arreglo[j] = arreglo[j + 1];
                        arreglo[j + 1] = temp;
                    }
                }
            }
        }
    }
}
