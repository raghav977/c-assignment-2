
abstract class Vehicle
{

    public abstract void StartEngine();
    public abstract void StopEngine();

    public void DisplayInfo()
    {
        Console.WriteLine("This is a vehicle.");
    }
    
}


class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started.");
    }
    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}

class Car: Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}

