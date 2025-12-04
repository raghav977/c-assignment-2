using System;
using System.Collections.Generic;
using System.Linq;

namespace task5
{
    class Program
    {
        static void Main(string[] args)
        {


            List<CashierSales> sales = new()
            {
                new CashierSales{ CashierName="A", Sales=5000 },
                new CashierSales{ CashierName="B", Sales=7000 },
                new CashierSales{ CashierName="C", Sales=9000 }
            };

            Console.WriteLine("Total Cashiers: " + sales.Count());
            Console.WriteLine("Total Sales: " + sales.Sum(s => s.Sales));
            Console.WriteLine("Highest: " + sales.Max(s => s.Sales));
            Console.WriteLine("Lowest: " + sales.Min(s => s.Sales));
            Console.WriteLine("Average: " + sales.Average(s => s.Sales));


            List<Applicant> applicants = new()
            {
                new Applicant{Name="A", Age=17},
                new Applicant{Name="B", Age=19},
                new Applicant{Name="C", Age=21}
            };

            Console.WriteLine("\nAny under 18? " + applicants.Any(a => a.Age < 18));
            Console.WriteLine("All above 16? " + applicants.All(a => a.Age > 16));


            List<Song> songs = new()
            {
                new Song{ Title="S1", Duration=120},
                new Song{ Title="S2", Duration=360},
                new Song{ Title="S3", Duration=500}
            };

            Console.WriteLine("\nFirst Song: " + songs.First().Title);
            Console.WriteLine("Last Song: " + songs.Last().Title);
            Console.WriteLine("First Above 4 min: " + songs.First(s => s.Duration > 240).Title);

            var safe = songs.FirstOrDefault(s => s.Duration > 600);
            Console.WriteLine("First above 10 min: " + (safe?.Title ?? "Not Found"));
        }
    }
}
