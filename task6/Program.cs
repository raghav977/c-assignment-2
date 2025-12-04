using System;
using System.Collections.Generic;
using System.Linq;

namespace task6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========= TOUR BOOKING MARKET ANALYSIS =========\n");

            List<TourBooking> tours = new()
            {
                new TourBooking { CustomerName="Ramesh", Destination="Pokhara", Price=8000, DurationInDay=3, IsInternational=false },
                new TourBooking { CustomerName="Sita", Destination="Bali", Price=45000, DurationInDay=6, IsInternational=true },
                new TourBooking { CustomerName="John", Destination="Dubai", Price=30000, DurationInDay=5, IsInternational=true },
                new TourBooking { CustomerName="Asha", Destination="Chitwan", Price=12000, DurationInDay=5, IsInternational=false },
                new TourBooking { CustomerName="Bikash", Destination="Thailand", Price=40000, DurationInDay=4, IsInternational=true }
            };

            // STEP 1: Filter
            var filtered = tours
                .Where(t => t.Price > 10000 && t.DurationInDay > 4);

            // STEP 2: Transform (Project)
            var projected = filtered
                .Select(t => new TourSummary
                {
                    CustomerName = t.CustomerName,
                    Destination = t.Destination,
                    Category = t.IsInternational ? "International" : "Domestic",
                    Price = t.Price
                });

            // STEP 3: Sort (Domestic first → then International)
            var sorted = projected
                .OrderBy(t => t.Category)      
                .ThenBy(t => t.Price);         

            // STEP 4: now Clean Output
            Console.WriteLine("---- FINAL SORTED TOUR SUMMARY ----\n");

            foreach (var t in sorted)
            {
                Console.WriteLine(
                    $"Customer: {t.CustomerName}\n" +
                    $"Destination: {t.Destination}\n" +
                    $"Category: {t.Category}\n" +
                    $"Price: Rs. {t.Price}\n" +
                    $"---------------------------------------");
            }
        }
    }
}
