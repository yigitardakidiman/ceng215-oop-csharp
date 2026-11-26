// Full Name: Yiğit Arda Kıdıman
// Student ID: 240208425
// Question: Q1 - Welcome Message

using System;

namespace Q1_WelcomeMessage
{
    internal class Program
    {
        // 1. Create ShowWelcome() with no parameters and a void return type.
        static void ShowWelcome()
        {
            // 2. Read the user's name into a string variable.
            Console.Write("Enter your name: ");
            string name = Console.ReadLine() ?? "";

            // 3. Display the welcome message.
            Console.WriteLine($"Welcome, {name}!");
        }

        static void Main(string[] args)
        {
            // 4. Call the method from Main().
            ShowWelcome();
        }
    }
}
