namespace task6;

class Program
{
    static void Main(string[] args)
    {
        // creates a list <String> contianing the names of 3 of your favorite fruits

        List<string> fruits = new List<string> { "Apple", "Banana", "Mango" };

        // adds new fruit to the list
        fruits.Add("Orange");

        // remove a fruit from the list
        fruits.Remove("Banana");


        // print all the fruits in the list using foreach loop
        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine("fruit: " + fruit);
        }


        // Creates a Dictionary<int, string> where keys are fruit IDs (1,2,3) and values are the fruit names.
        Dictionary<int, string> fruitDictionary = new Dictionary<int, string>
        {
            { 1, "Apple" },
            { 2, "Banana" },
            { 3, "Mango" }
        };

        // Adds a new entry to the dictionary and prints all key-value pairs.x

        fruitDictionary.Add(4, "Orange");
        Console.WriteLine("\nFruit Dictionary:");
        foreach (KeyValuePair<int, string> entry in fruitDictionary)
        {
            Console.WriteLine("ID: " + entry.Key + ", Fruit: " + entry.Value);
        }
    }
}
