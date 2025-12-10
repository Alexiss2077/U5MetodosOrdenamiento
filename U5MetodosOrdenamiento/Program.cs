using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U5MetodosOrdenamiento         //////// CESAR ALEXIS DE LUNA JIMENEZ   I24050023
{
    internal class Program
    {

        static void Mostrar(int[] arr)
        {
            Console.WriteLine("\nLista ordenada:");
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("===== MÉTODOS DE ORDENAMIENTO =====");
                Console.WriteLine("1. Burbuja");
                Console.WriteLine("2. Selección");
                Console.WriteLine("3. Inserción");
                Console.WriteLine("4. QuickSort");
                Console.WriteLine("5. MergeSort");
                Console.WriteLine("6. ShellSort");
                Console.WriteLine("7. Salir");
                Console.WriteLine("Elige una opción: ");

                string opcion = Console.ReadLine();
                int[] lista = { 64, 25, 12, 22, 11 };

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\nMétodo Burbuja");
                        BubbleSort.Sort(lista);
                        Mostrar(lista);
                        break;

                    case "2":
                        Console.WriteLine("\nMétodo Selección");
                        SelectionSort.Sort(lista);
                        Mostrar(lista);
                        break;

                    case "3":
                        Console.WriteLine("\nMétodo Inserción");
                        InsertionSort.Sort(lista);
                        Mostrar(lista);
                        break;

                    case "4":
                        Console.WriteLine("\nMétodo QuickSort");
                        QuickSort.Sort(lista, 0, lista.Length - 1);
                        Mostrar(lista);
                        break;

                    case "5":
                        Console.WriteLine("\nMétodo MergeSort");
                        MergeSort.Sort(lista);
                        Mostrar(lista);
                        break;

                    case "6":
                        Console.WriteLine("\nMétodo ShellSort");
                        ShellSort.Sort(lista);
                        Mostrar(lista);
                        break;

                    case "7":
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresiona cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}
