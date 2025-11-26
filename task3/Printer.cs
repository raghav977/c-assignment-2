class Printer
{
    public void Print(string message)
    {
        Console.WriteLine(message);
    }
    public void Print(int number)
    {
        Console.WriteLine(number);
    }
    public void Print(string message,int number)
    {
        Console.WriteLine(message + " " + number);
    }

}