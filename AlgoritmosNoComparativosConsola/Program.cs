using System;

namespace AlgoritmosNoComparativos
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== MENU PRINCIPAL =====\n");
                Console.WriteLine("1. Bucket Sort");
                Console.WriteLine("2. Count Sort");
                Console.WriteLine("3. Radix Sort");
                Console.WriteLine("0. Salir");
                Console.Write("\nSeleccione una opción: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": RunBucketSort(); break;
                    case "2": RunCountSort(); break;
                    case "3": RunRadixSort(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // ---------------------
        //  SUBMENUS POR ALGORITMO
        // ---------------------

        static void RunBucketSort()
        {
            Console.Clear();
            Console.WriteLine("Bucket Sort\n");

            int[] arr = ChooseArray(
                BucketSort.DefaultArray(),
                () => BucketSort.GenerateRandomArray()
            );

            Console.WriteLine("\nArray original: " + string.Join(", ", arr));
            BucketSort.Sort(arr);
            Console.WriteLine("Array ordenado: " + string.Join(", ", arr));
            Console.ReadKey();
        }

        static void RunCountSort()
        {
            Console.Clear();
            Console.WriteLine("Count Sort\n");

            int[] arr = ChooseArray(
                CountSort.DefaultArray(),
                () => CountSort.GenerateRandomArray()
            );

            Console.WriteLine("\nArray original: " + string.Join(", ", arr));
            // OJO: CountSort devuelve un nuevo array, no modifica el original
            int[] sorted = CountSort.Sort(arr);
            Console.WriteLine("Array ordenado: " + string.Join(", ", sorted));
            Console.ReadKey();
        }

        static void RunRadixSort()
        {
            Console.Clear();
            Console.WriteLine("Radix Sort\n");

            int[] arr = ChooseArray(
                RadixSort.DefaultArray(),
                () => RadixSort.GenerateRandomArray()
            );

            Console.WriteLine("\nArray original: " + string.Join(", ", arr));
            RadixSort.Sort(arr);
            Console.WriteLine("Array ordenado: " + string.Join(", ", arr));
            Console.ReadKey();
        }

        // ---------------------
        //  MÉTODO GENERAL PARA ELEGIR ARREGLO
        // ---------------------
        static int[] ChooseArray(int[] defaultArray, Func<int[]> generator)
        {
            Console.WriteLine("1. Usar arreglo por defecto");
            Console.WriteLine("2. Generar arreglo aleatorio");
            Console.Write("\nSeleccione una opción: ");

            string opt = Console.ReadLine();

            if (opt == "1")
                return (int[])defaultArray.Clone();

            if (opt == "2")
                return generator();

            Console.WriteLine("Opción inválida, usando arreglo por defecto...");
            return (int[])defaultArray.Clone();
        }
    }
}