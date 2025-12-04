namespace task3;


class Program


{
    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {
            foreach (var num in numbers)
                if (condition(num))
                    Console.Write(num + " ");
            Console.WriteLine();
        }
    static void Main(string[] args)
    {

            int[] nums = { 5, 10, 15, 25, 21, 30 };

            Console.Write("Even: ");
            ProcessNumbers(nums, n => n % 2 == 0);

            Console.Write("Greater than 10: ");
            ProcessNumbers(nums, n => n > 10);
    }
}
