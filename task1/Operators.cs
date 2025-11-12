using System;

namespace Operators;

public class Operators
{
    public static void Add(int a, int b)
    {
        Console.WriteLine("Sum: " + (a + b));
    }
    public static void Subtract(int a, int b)
    {
        Console.WriteLine("Difference: " + (a - b));
    }
    public static void Multiply(int a, int b)
    {
        Console.WriteLine("Product: " + (a * b));
    }

    public static void Divide(int a, int b)
    {
        if (b != 0)
        {
            Console.WriteLine("Quotient: " + (a / b));
        }
        else
        {
            Console.WriteLine("Error: Division by zero");
        }
    }
    public static void OddEvenFinder(int n)
    {
        String result = (n % 2 == 0) ? "Even" : "Odd";
        Console.WriteLine("The number is " + result);
    }
}