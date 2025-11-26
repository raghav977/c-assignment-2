namespace task2;

class Program
{
    static void Main(string[] args)
    {
        Vehicle v1 = new Vehicle("Toyota","120mph");
        v1.Start();
        v1.DisplayInfo();
        v1.Stop();

        Car c1 = new Car("Honda","130mph",5);
        c1.Start();
        c1.DisplayInfo();
        c1.Stop();

        Motorcycle m1 = new Motorcycle("Yamaha","150mph",2);
        m1.Start();
        m1.DisplayInfo();
        m1.Stop();

    }
}
