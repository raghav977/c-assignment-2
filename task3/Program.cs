using System.Reflection.Metadata;

namespace task3;

class Program
{
    static void Main(string[] args)
    {
        // Console.WriteLine("Hello, World!")
        byte a;

        a = 23;
        short b;
        b = 1500;
        int c;
        c = 100000;

        float d;
        d = 12.7f;

        double e;
        e = 34.56789;

        decimal f;
        f = 123.456789m;

        char ch;
        ch = 'A';

        bool isTrue;
        isTrue = true;


        // converting the integer value 42 to a string and store in new variable
        int num = 42;
        string str = num.ToString();


        // convert the string "3.14" to a double and store in new variable
        string piString = "3.14";
        double piValue = Convert.ToDouble(piString);
// 
        // Print all variables to the console with appropriate labels showing their types and values

        Console.WriteLine("Byte value: " + a);
        Console.WriteLine("Short value: " + b);
        Console.WriteLine("Integer value: " + c);
        Console.WriteLine("Float value: " + d);
        Console.WriteLine("Double value: " + e);
        Console.WriteLine("Decimal value: " + f);
        Console.WriteLine("Character value: " + ch);
        Console.WriteLine("Boolean value: " + isTrue);

        Console.WriteLine("String value (from integer): " + str);
        Console.WriteLine("Double value (from string): " + piValue);

    }
}
