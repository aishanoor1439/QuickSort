using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickSort
{
    internal class Program
    {
        static void Main()
        {
            int[] arr = { 33, 10, 55, 71, 29, 5, 90, 12 };

            QuickSort qs = new QuickSort();

            Console.WriteLine("Original Array:");
            qs.PrintArray(arr);

            qs.QuickSortAlgo(arr, 0, arr.Length - 1);

            Console.WriteLine("\nSorted Array:");
            qs.PrintArray(arr);
        }
    }
}
