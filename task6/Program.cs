namespace task6;

class Program
{
    static void Main(string[] args)
    {
        // number wala
        try
        {
            Console.WriteLine("Please enter the number");
            int number = Int32.Parse(Console.ReadLine());


        }
        catch (FormatException ex)
        {
            Console.WriteLine("Invalid input");
        }
        finally{
            Console.WriteLine("Program executed finally");
            
        }

        FormatWala ft = new FormatWala();
        try
        {
            Console.WriteLine("Please enter the Password");
            String password = Console.ReadLine();
            Console.WriteLine(ft.passwordStrength(password));

        }
        catch(FormatException ex)
        {
            Console.WriteLine(ex.Message);
            
        }
    }
}
