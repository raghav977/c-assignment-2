namespace task2;

class Vehicle
{
    private string brand
    {
        get;
        set ;
    }
    private string speed
    {
        get;
        set;
    }

    public Vehicle(string brand,string speed)
    {
        this.brand = brand;
        this.speed = speed;
    }



    public void Start()
    {
        Console.WriteLine("The vehicle is starting.");
    }
    public void Stop()
    {
        Console.WriteLine("The vehicle is stopping.");
    }
    public void DisplayInfo()
    {
        Console.WriteLine("Brand: " + brand);
        Console.WriteLine("Speed: " + speed);
    }
}


class Car: Vehicle
{
    private int numberOfSeats;


    public Car(string brand,string speed,int numberOfSeats): base(brand,speed)
    {

        this.numberOfSeats = numberOfSeats;
    }

    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Number of Seats: " + numberOfSeats);
    }
}

class Motorcycle: Vehicle
{
    private int numberOfSeats;
    

    
    public Motorcycle(string brand,string speed,int numberOfSeats):base(brand,speed)
    {

        this.numberOfSeats = numberOfSeats;
    }

    public void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Number of Seats: " + numberOfSeats);
    }
}