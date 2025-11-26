namespace task3nextpart;

class Teacher
{
    private string name;

    public void Teaching()
    {
        Console.WriteLine("Teacher is teaching in english .");
    }
    public virtual void SalaryInfo()
    {
        Console.WriteLine("This is sealed method .");
    }



}

class SealedClass : Teacher
{
    public sealed override void SalaryInfo()
    {
        Console.WriteLine("This is sealed method in sealed class .");
    }
}


class NepaliTeacher : SealedClass
{
    public void Teaching()
    {
        Console.WriteLine("Teacher is teaching in nepali .");
    }
    // public override void SalaryInfo()
    // {
    //     Console.WriteLine("This is not allowed .");
    // }

}

class EnglishTeacher : SealedClass
{
    public void Teaching()
    {
        Console.WriteLine("Teacher is teaching in english .");
    }

}