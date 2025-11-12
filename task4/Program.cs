namespace task4;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        Day da = new Day();
        try
        {
            Console.WriteLine("eNTER THE DAY OF WEEK");
            int number = Int32.Parse(Console.ReadLine());
           Console.WriteLine(da.day_of_week(number));

        }
        catch(FormatException ex)
        {
            Console.WriteLine("Please enter the inumber");
            
        }
    }
}
