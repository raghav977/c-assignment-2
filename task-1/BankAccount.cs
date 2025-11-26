namespace task_1;

using System;

class BankAccount
{
    private readonly string accountNumber;


    private double balance;


    public string AccountNumber
    {
        get { return accountNumber; }
    }


    public double Balance
    {
        get { return balance; }
    }

    public BankAccount(string accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number cannot be empty", nameof(accountNumber));

        this.accountNumber = accountNumber;
        this.balance = 0;
    }

    public void Deposit(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Deposit amount cannot be negative", nameof(amount));

        balance += amount;
        Console.WriteLine("Deposited: " + amount);
    }

    public void Withdraw(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Withdraw amount cannot be negative", nameof(amount));

        if (amount > balance)
        {
            throw new InvalidOperationException("Insufficient funds");
        }

        balance -= amount;
        Console.WriteLine("Withdrew: " + amount);
    }
}