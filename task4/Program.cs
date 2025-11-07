namespace task4;

class Program
{
    static void Main(string[] args)
    {
        int[] number = { 100, 20, 10, 40, 50 };
        Console.WriteLine("Original array: ");
        foreach (int num in number)
        {
            Console.Write(num + " ");
        }

        // uses array.sort() method to sort the array in ascending order

        Array.Sort(number);
        Console.WriteLine("\nSorted array in ascending order: ");
        foreach (int num in number)
        {
            Console.Write(num + " ");
        }

        // uses array.reverse() method to sort the array in descending order
        Array.Reverse(number);
        Console.WriteLine("\nSorted array in descending order: ");
        foreach (int num in number)
        {
            Console.Write(num + " ");
        }

        // print each element of the array using for loop
        Console.WriteLine("\nArray elements using for loop: ");
        for (int i = 0; i < number.Length; i++)
        {
            Console.Write(number[i] + " ");
        }

        // use array.indexof to find the position of a specific element in the array

        int index = Array.IndexOf(number, 40);
        Console.WriteLine("\nIndex of element 40: " + index);
    }
}
