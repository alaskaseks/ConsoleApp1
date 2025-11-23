using System.Diagnostics.Metrics;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region N1
            int[] arr = { 3, 0, 5, 0, 7, 2, 0, 9 };
            foreach (int x in arr)
            {
                Console.Write("{0} ", x);
            }
            Console.WriteLine();

            int count = 0;
            foreach (int i in arr)
            {
                if (i == 0)
                    count++;
            }
            int[] Array = new int[arr.Length - count];
            int index = 0;
            foreach (int j in arr)
            {
                if (j != 0)
                {
                    Array[index++] = j;
                }
            }
            foreach (int x in Array)
            {
                Console.Write("{0} ", x);
            }
            Console.WriteLine();
            int[] Arr = new int[arr.Length];
            for (int i = 0; i < Array.Length; i++)
            {
                Arr[i] = Array[i];
            }
            for (int i = Array.Length; i < arr.Length; i++)
            {
                Arr[i] = -1;
            }
            foreach (int x in Arr)
            {
                Console.Write("{0} ", x);
            }
            Console.WriteLine();
            #endregion

            #region N2
            int[] r = { 1, -2, 3, -4, 5, -6, 7, -8 };
            int[] r2 = new int[r.Length];
            int left = 0;
            int right = r.Length - 1;
            Console.WriteLine();
            foreach (int p in r)
            {
                if (p < 0)
                {
                    r2[left] = p;
                    left++;
                }
                else
                {
                    r2[right] = p;
                    right--;
                }
                for (int i = 0; i < r2.Length; i++)
                {
                    Console.Write($"{r2[i]} ");
                }
            }

            #endregion
            Console.WriteLine();
            #region N3
            int[] v = { 1, -2, 3, -4, 1, -6, 7, -8 };
            Console.Write("Enter num: ");
            int input = Convert.ToInt32(Console.ReadLine());
            int Counter = 0;
            foreach (int num in v)
            {
                if (num == input) Counter++;
            }
            Console.WriteLine($"{Counter}");
            #endregion

            Console.WriteLine();
            #region N4
            int row = 4;
            int col = 4;
            int[][] array = {
            new int[] {1, 2, 3, 4},
            new int[] {5, 6, 7, 8},
            new int[] {9, 0, 1, 2},
            new int[] {3, 4, 5, 6}
};

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{array[i][j]} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            Console.Write("Enter col1: ");
            int col1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter col2: ");
            int col2 = Convert.ToInt32(Console.ReadLine());
            col1--;
            col2--;
            Console.WriteLine();

            for (int i = 0; i < row; i++)
            {
                int temp = array[i][col1];
                array[i][col1] = array[i][col2];
                array[i][col2] = temp;
            }

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write($"{array[i][j]} ");
                }
                Console.WriteLine();
            }
            #endregion
        }
    }
}
