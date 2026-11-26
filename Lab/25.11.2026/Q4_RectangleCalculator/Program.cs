// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q4 - Rectangle Calculator

using System;

namespace Q4_RectangleCalculator
{
    internal class Program
    {
        static double CalculateArea(double width, double height)
        {
            return width * height;
        }

        static double CalculatePerimeter(double width, double height)
        {
            return 2 * (width + height);
        }

        static void Main(string[] args)
        {
            // 1. Read the width and height in Main().
            Console.Write("Enter width: ");
            double width = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter height: ");
            double height = Convert.ToDouble(Console.ReadLine());

            // 2. If either value is zero or negative, display Invalid dimensions.
            if (width <= 0 || height <= 0)
            {
                Console.WriteLine("Invalid dimensions.");
                return;
            }

            // 3. Call CalculateArea() and CalculatePerimeter() with both values.
            double area = CalculateArea(width, height);
            double perimeter = CalculatePerimeter(width, height);

            // 4. Display the returned results to two decimal places.
            Console.WriteLine($"Area: {area:F2}");
            Console.WriteLine($"Perimeter: {perimeter:F2}");
        }
    }
}
