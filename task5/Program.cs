namespace task5;

class Program
{
    static void Main(string[] args)
    {
        // 1. create the date time variable representing your birthday

        DateTime birthday = new DateTime(2005, 10, 02);
        // create the another variable datetime representing the current date

        DateTime currentDate = DateTime.Now;

        // calculate the age using timespan
        TimeSpan ageSpan = currentDate - birthday;
        
        // print birthdate, current date and age in years

        Console.WriteLine("Birthdate: " + birthday.ToShortDateString());
        Console.WriteLine("Current Date: " + currentDate.ToShortDateString());
        Console.WriteLine("Age in years: " + (ageSpan.Days / 365));


        // adds 10 days to your birthday and print the resulting date
        DateTime newDate = birthday.AddDays(10);
        Console.WriteLine("Birthday after adding 10 days: " + newDate.ToShortDateString());
    }
}
