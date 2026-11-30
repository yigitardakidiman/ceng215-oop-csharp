using System;
using System.Collections.Generic;

namespace CENG215
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int n = 5;

            for(int i = n; i >= 1 ; i--)
            {
                for(int s = 1; s <= n - i; s++)
                {
                    Console.Write(" ");
                }

                for(int k = 1; k <= 2 * i - 1; k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }
            
        }
    }
}