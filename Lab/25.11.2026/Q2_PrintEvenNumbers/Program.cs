// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q2 - Print Even Numbers

using System;

namespace Q2_PrintEvenNumbers
{
    internal class Program
    {
        static void PrintEvenNumbers(int n)
        {
            // 3. Loop from 2 to n, increasing by 2, and print each number.
            Console.Write("Even numbers: ");
            for (int i = 2; i <= n; i += 2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // 1. Read a positive integer N in Main().
            Console.Write("Enter N: ");
            int n = Convert.ToInt32(Console.ReadLine());

            // 2. Pass it to PrintEvenNumbers(int n).
            PrintEvenNumbers(n);
        }
    }
}
