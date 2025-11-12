
// using task3;
namespace task3;

class IfSwitch
{
    public String useIf(int age)
    {
        if (age <= 0)
        {
            return "Invalid age, age starts from 1";
        }
        if (age < 13)
        {
            return "Child";
        }
        else if (age >= 13 || age <= 19)
        {
            return "Teenager";
        }
        else
        {
            return "Adult";
        }

    }

}