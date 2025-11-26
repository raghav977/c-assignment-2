namespace task3;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Printer printer = new Printer();
        printer.Print("Hello, World!");
        printer.Print(123);
        printer.Print("The number is", 456);
    }
}
