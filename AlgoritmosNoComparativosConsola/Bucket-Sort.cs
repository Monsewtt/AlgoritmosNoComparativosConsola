using System;
using System.Collections.Generic;

public static class BucketSort
{

    public static int[] DefaultArray()
    {
        return new int[] { 4, 2, 3, 5, 5, 7, 1 };
    }

    public static int[] GenerateRandomArray()
    {
        Random rnd = new Random();
        int size = rnd.Next(5, 10);
        int[] arr = new int[size];
        for (int i = 0; i < size; i++)
            arr[i] = rnd.Next(0, 10);
        return arr;
    }
    public static void Sort(int[] array)
    {
        if (array == null || array.Length == 0) return;

        // 1. Buscar el máximo
        int max = array[0];
        foreach (var num in array)
        {
            if (num > max) max = num;
        }

        // 2. Crear las cubetas (Buckets)
        List<int>[] buckets = new List<int>[max + 1];
        for (int i = 0; i <= max; i++)
            buckets[i] = new List<int>();

        // 3. Distribuir
        foreach (int num in array)
        {
            buckets[num].Add(num);
        }

        // 4. Recolectar (Ordenar)
        int idx = 0;
        foreach (var bucket in buckets)
        {
            foreach (int num in bucket)
            {
                array[idx++] = num;
            }
        }
    }
}