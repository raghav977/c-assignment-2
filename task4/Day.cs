namespace task4;

using System;

class Day
{
    public String day_of_week(int n)
    {
        switch (n)
        {
            case 1:
                return "Sunday";

            case 2:
                return "Monday";
            case 3:
                return "Tuesday";
            case 4:
                return "Wednesday";

            case 5:
                return "Thursday";
            case 6:
                return "Friday";
            case 7:
                return "Saturday";
            default:
                return "Invalid day number";
        }
    }
}