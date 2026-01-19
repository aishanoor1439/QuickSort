using System;

namespace QuickSort
{
    internal class QuickSort
    {
        // Quick Sort function
        public void QuickSortAlgo(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int pivotIndex = Partition(arr, left, right);

                QuickSortAlgo(arr, left, pivotIndex - 1);   // Left side
                QuickSortAlgo(arr, pivotIndex + 1, right);  // Right side
            }
        }

        // Partition using LEFTMOST element as pivot
        private int Partition(int[] arr, int left, int right)
        {
            int pivot = arr[left];   // FIRST element pivot
            int i = left + 1;
            int j = right;

            while (true)
            {
                // Move i forward while arr[i] <= pivot
                while (i <= right && arr[i] <= pivot)
                    i++;

                // Move j backward while arr[j] > pivot
                while (arr[j] > pivot)
                    j--;

                // If pointers cross, stop
                if (i > j)
                    break;

                // Swap arr[i] and arr[j]
                Swap(ref arr[i], ref arr[j]);
            }

            // Place pivot in correct position
            Swap(ref arr[left], ref arr[j]);

            return j;
        }

        private void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }

        public void PrintArray(int[] arr)
        {
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine();
        }

        
    }
}
