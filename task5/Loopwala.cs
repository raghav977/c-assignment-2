
namespace task5;

using System;

public class LoopWala
{
    public void useForLoop(int n)
    {
        int sum = 0;
        for (int i = 0; i <= n; i++)
        {
            sum += i;

        }
        Console.WriteLine($"The sum is {sum}");
    }

    public void useWhileLoop(int n)
    {
        int i = 1;
        while (i <= n)
        {
            if (i % 4 == 0)
            {
                continue;
            }
            if (i == 15)
            {
                break;
            }
            i++;
            Console.WriteLine(i);
        }
    }
    public int sumOfAllElements (int[] arr)
    {
        int sum = 0;
        foreach (int i in arr)
        {
            sum += i;

        }
        return sum;
        
    }
}