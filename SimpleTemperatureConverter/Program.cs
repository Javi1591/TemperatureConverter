/*
Name: Xavier Nazario
COP2360 - Assignment 2
Aug 21, 2024
Collaboration Statement: I used the assistance of Youtube and Chapter 9 of the textbook.
While reading Chapter 5, I used three Youtube channels for further visualization
and understanding of the concepts. The channels and their related videos are:
Bro Code, with the videos - C# if statements, C# switches, C# conditional operator
tutorialsEU - C#, with the video - C# Pattern Matching - Improve your c# skills in 6 minutes
TutorialGenius.com, with the video - 4-5. Boolean Operators | C# Programming for Absolute Beginners.
While coding the assignment, looked ahead into chapter 9 to properly format all inputs and outputs. I was
encountering errors when entering lowercase values for the unit.

*/

using System;

namespace SimpleTemperatureConverter;

class Program
{
    static void Main(string[] args)
    {
        // Display Instructions
        Console.WriteLine("When prompted please enter the required information.");
        Console.WriteLine("Enter temperature in unit measured, 'C' for Celsius or 'F' for Fahrenheit.");
        Console.WriteLine("Then enter the numerical temperature.");

        // Prompt for answer
        // Declare unit variable
        Console.WriteLine("Please input 'C' or 'F': ");
        string unit = Console.ReadLine();


        // Use if-else statement
        // Remeber null values
        if (unit != null)
        {
            // Allows for Upper or lowercase characters
            unit = unit.ToUpper();

            // Celsius to Fahrenheit
            if (unit == "C")
            {
                // Prompt for numerical temperature
                // Declare celsius and fahrenheit variables
                // Use double
                // F = (C * 9 / 5) + 32
                Console.WriteLine("Please input the numerical temperature: ");
                double celsius = Convert.ToDouble(Console.ReadLine());
                double fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"{fahrenheit}°F.");
            }
            // Fahrenheit to Celsius
            else if (unit == "F")
            {
                // Prompt for numerical temperature
                // Use same fahrenheit and celsius variables
                // Use double
                // C = (F - 32) * 5 / 9
                Console.WriteLine("Please input the numerical temperature: ");
                double fahrenheit = Convert.ToDouble(Console.ReadLine());
                double celsius = (fahrenheit - 32) * 5 / 9;
                Console.WriteLine($"{celsius}°C.");
            }
            // Input other than 'C' or 'F'
            else
            {
                Console.WriteLine("Invalid unit entered. Please use 'C' or 'F' specifically.");
            }

        }
    }
}