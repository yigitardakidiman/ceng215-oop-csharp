// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q6 - Student Grade Analysis

using System;

namespace Q6_StudentGradeAnalysis
{
    internal class Program
    {
        // 2. In CalculateAverage(), sum the grades using foreach and return (double)sum / grades.Length.
        static double CalculateAverage(int[] grades)
        {
            int sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            return (double)sum / grades.Length;
        }

        // 3. In CountPassed(), count grades of 50 or above using foreach and return the count.
        static int CountPassed(int[] grades)
        {
            int count = 0;
            foreach (int grade in grades)
            {
                if (grade >= 50)
                {
                    count++;
                }
            }
            return count;
        }

        static void Main(string[] args)
        {
            // 1. Create the array { 75, 40, 90, 60, 85 } in Main().
            int[] grades = { 75, 40, 90, 60, 85 };

            // 4. Call both methods from Main() and display the average to two decimal places and the pass count.
            double average = CalculateAverage(grades);
            int passedCount = CountPassed(grades);

            Console.WriteLine($"Average grade: {average:F2}");
            Console.WriteLine($"Number of students who passed: {passedCount}");
        }
    }
}
