using System.Net.NetworkInformation;
using System.Reflection.Metadata;

namespace task2;

class Circle
{
    const double PI = 3.14;


   
    public double Area(double radius)
    {
        return PI * radius * radius;
    }
    public double Perimeter(double radius)
    {
        return 2 * PI * radius;
    }

     public static void Main(String[] args)
    {
        // PI = 2.34;
        // error: The left-hand side of an assignment must be a variable, property or indexer
        Circle circle = new Circle();
        double area = circle.Area(5);
        double perimeter = circle.Perimeter(5);
        Console.WriteLine("Area: " + area);
        Console.WriteLine("Perimeter: " + perimeter);
       

    }


    

}