using System;
using System.Collections.Generic;
using System.Linq;

namespace task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Squared numbers
            List<int> list = new List<int> { 1, 2, 3, 4, 5 };
            var squared = list.Select(x => x * x).ToList();
            Console.WriteLine("Squared: " + string.Join(", ", squared));

            // Books
            List<Book> books = new()
            {
                new Book { Name = "Book A", Price = 800 },
                new Book { Name = "Book B", Price = 1500 },
                new Book { Name = "Book C", Price = 2500 }
            };

            var premiumBooks = books.Where(b => b.Price > 1000);
            Console.WriteLine("Premium Books:");
            foreach (var b in premiumBooks)
                Console.WriteLine($"- {b.Name}: {b.Price}");

            // Students
            List<Student> students = new()
            {
                new Student { Name = "Raghav" },
                new Student { Name = "Shyam" },
                new Student { Name = "Ram" }
            };

            var sorted = students.OrderBy(s => s.Name);
            Console.WriteLine("Sorted Students:");
            foreach (var s in sorted)
                Console.WriteLine(s.Name);
        }
    }

    class Book
    {
        public string Name { get; set; }
        public int Price { get; set; }
    }

    class Student
    {
        public string Name { get; set; }
    }
}
