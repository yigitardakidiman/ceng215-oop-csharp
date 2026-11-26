// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q5 - Count Digits

using System;

namespace Q5_CountDigits
{
    internal class Program
    {
        // 1. Receive a positive integer as a parameter.
        static int CountDigits(int number)
        {
            // 2. Set count to 0.
            int count = 0;

            // 3. While the number is greater than 0, divide it by 10 and increment count.
            while (number > 0)
            {
                number = number / 10;
                count++;
            }

            // 4. Return count.
            return count;
        }

        static void Main(string[] args)
        {
            Console.Write("Enter a positive integer: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int digits = CountDigits(number);
            Console.WriteLine($"Number of digits: {digits}");
        }
    }
}
