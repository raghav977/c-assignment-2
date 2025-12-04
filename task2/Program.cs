using System;

namespace task2
{
    class Program
    {
        static void Main(string[] args)
        {

            Calculate calcAdd = DeligateW.Add;
            Calculate calcSub = DeligateW.Subtract;

            Console.WriteLine("Add: " + calcAdd(10, 5));
            Console.WriteLine("Subtract: " + calcSub(10, 5));


            double originalPrice = 1000;

            DiscountStrategy festival = DeligateW.FestivalDiscount;
            DiscountStrategy seasonal = DeligateW.SeasonalDiscount;
            DiscountStrategy none = DeligateW.NoDiscount;

            Console.WriteLine("\nOriginal Price: " + originalPrice);
            Console.WriteLine("Festival Discount: " + DeligateW.CalculateFinalPrice(originalPrice, festival));
            Console.WriteLine("Seasonal Discount: " + DeligateW.CalculateFinalPrice(originalPrice, seasonal));
            Console.WriteLine("No Discount: " + DeligateW.CalculateFinalPrice(originalPrice, none));
        }
    }
}
