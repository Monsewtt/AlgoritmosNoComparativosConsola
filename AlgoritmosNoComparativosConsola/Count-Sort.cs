using System;
using System.Linq;

namespace AlgoritmosNoComparativos
{
    public static class CountSort
    {
        public static int[] DefaultArray() => new int[] { 1, 4, 1, 2, 7, 5, 2 };

        public static int[] GenerateRandomArray()
        {
            Random rnd = new Random();
            int[] arr = new int[10];

            for (int i = 0; i < arr.Length; i++) arr[i] = rnd.Next(0, 10);
            return arr;
        }
        public static int[] Sort(int[] arr)
        {
            if (arr == null || arr.Length == 0) return arr;

            int max = arr.Max();
            int[] output = new int[arr.Length];
            int[] count = new int[max + 1];

            foreach (int num in arr) count[num]++;

            for (int i = 1; i <= max; i++) count[i] += count[i - 1];

            for (int i = arr.Length - 1; i >= 0; i--)
            {
                output[count[arr[i]] - 1] = arr[i];
                count[arr[i]]--;
            }

            return output;
        }
    }
}