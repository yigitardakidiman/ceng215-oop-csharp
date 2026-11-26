// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q3 - Read a Valid Grade

using System;

namespace Q3_ReadValidGrade
{
    internal class Program
    {
        // 1. Create ReadGrade() with no parameters and an int return type.
        static int ReadGrade()
        {
            // 2. Read a grade and repeat while it is outside 0-100.
            Console.Write("Enter a grade: ");
            int grade = Convert.ToInt32(Console.ReadLine());

            while (grade < 0 || grade > 100)
            {
                Console.WriteLine("Invalid grade. Try again.");
                Console.Write("Enter a grade: ");
                grade = Convert.ToInt32(Console.ReadLine());
            }

            // 3. Return the valid grade.
            return grade;
        }

        static void Main(string[] args)
        {
            // 4. Call the method from Main(), store its result, and display it.
            int validGrade = ReadGrade();
            Console.WriteLine($"Accepted grade: {validGrade}");
        }
    }
}
