namespace task4;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Bike b = new Bike();
        b.StartEngine();
        b.StopEngine();

        Car c = new Car();
        c.StartEngine();
        c.StopEngine();
    }
}
