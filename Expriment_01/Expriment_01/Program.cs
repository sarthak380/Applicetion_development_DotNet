using System;
using System.Threading;

class Experiment_01
{
    static void Main()
    {
        Console.WriteLine("===== C# Concept Demonstration =====");

        // --------------------------------------------------
        Console.WriteLine("\n------ Arithmetic Operations ------");

        double a = 10, b = 5;

        Console.WriteLine("Addition: " + (a + b));
        Console.WriteLine("Subtraction: " + (a - b));
        Console.WriteLine("Multiplication: " + (a * b));
        Console.WriteLine("Division: " + (a / b));

        // --------------------------------------------------
        Console.WriteLine("\n------ If Condition (Less Than) ------");

        int x = 5, y = 10;

        if (x < y)
            Console.WriteLine("x is less than y");
        else
            Console.WriteLine("x is greater than or equal to y");

        // --------------------------------------------------
        Console.WriteLine("\n------ Loop Example (For Loop) ------");

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Number: " + i);
        }

        // --------------------------------------------------
        Console.WriteLine("\n------ Array Example ------");

        int[] arr = { 10, 20, 30, 40 };

        foreach (int value in arr)
        {
            Console.WriteLine("Array Value: " + value);
        }

        // --------------------------------------------------
        Console.WriteLine("\n------ Switch Case Example ------");

        int choice = 2;

        switch (choice)
        {
            case 1:
                Console.WriteLine("Choice is 1");
                break;
            case 2:
                Console.WriteLine("Choice is 2");
                break;
            default:
                Console.WriteLine("Invalid Choice");
                break;
        }

        // --------------------------------------------------
        Console.WriteLine("\n------ Type Casting Example ------");

        double num = 12.75;
        int converted = (int)num;   

        Console.WriteLine("Original Double: " + num);
        Console.WriteLine("Converted to Int: " + converted);

        // --------------------------------------------------

        // --------------------------------------------------
        Console.WriteLine("\nProgram Finished.");
    }
}