namespace task_1;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("121212");
        Console.WriteLine("Account Number: " + account.AccountNumber);
        try
        {
            
        account.Deposit(1000);
        account.Withdraw(500);
        account.Withdraw(1000);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
