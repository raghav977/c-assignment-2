
namespace task2;
class NullOperation
{
    public static void PerformNullChecks()
    {
        String username = null;
        Console.WriteLine(username==null ? username : "Username is not available");

        String message = username ?? "username is not available";
        username ??= "hellow";
        Console.WriteLine($"message is {message}");
        Console.WriteLine($"username is {username}");


    }
}