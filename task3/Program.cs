namespace task3;

// using IfSwitch;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("enter the age");
        String age = Console.ReadLine();
        try
        {
        int ageToNumber = Int32.Parse(age);
            IfSwitch fa = new IfSwitch();
            Console.WriteLine(fa.useIf(ageToNumber));

        }
        catch(System.FormatException e)
        {
            Console.WriteLine("pLEASE input the integer");
            
        }




    }
}
