namespace task5;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!");
        LoopWala lp = new LoopWala();
        try
        {
            Console.WriteLine("Enter THE Number");

            int number = Int32.Parse(Console.ReadLine());
            lp.useForLoop(number);
            lp.useWhileLoop(number);
            int[] arr = [1, 2, 3, 4, 5];
            Console.WriteLine(lp.sumOfAllElements(arr));
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Invalid number");

        }
        

    }
}
