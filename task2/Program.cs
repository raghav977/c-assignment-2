namespace task2;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Calculator calculator = new Calculator();
        calculator.PrintWelcome();
        int sum = calculator.Add(5, 10);
        Console.WriteLine("Sum: " + sum);
        int product1 = calculator.Multiply(5, 4);
        Console.WriteLine("Product with two arguments: " + product1);
        int product2 = calculator.Multiply(5);
        Console.WriteLine("Product with one argument: " + product2);
    }
}
