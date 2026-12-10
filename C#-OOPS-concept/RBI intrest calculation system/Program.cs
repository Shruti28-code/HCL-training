
using System;

interface RBI
{
    void calculateInterest();
}

class SavingAccount : RBI
{
    double balance;

    public SavingAccount(double amount)
    {
        balance = amount;
    }

    public void calculateInterest()
    {
        double rate = 4;

        double interest = balance * rate / 100;

        Console.WriteLine("Saving Account Interest: " + interest);
    }
}

class CurrentAccount : RBI
{
    double balance;

    public CurrentAccount(double amount)
    {
        balance = amount;
    }

    public void calculateInterest()
    {
        // Current accounts generally do not earn interest.
        double rate = 0;

        double interest = balance * rate / 100;

        Console.WriteLine("Current Account Interest: " + interest);
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter Saving Account Balance: ");
        double savingBalance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Current Account Balance: ");
        double currentBalance = Convert.ToDouble(Console.ReadLine());

        SavingAccount saving = new SavingAccount(savingBalance);
        CurrentAccount current = new CurrentAccount(currentBalance);

        Console.WriteLine("\n--- Interest Details ---");

        saving.calculateInterest();
        current.calculateInterest();
    }
}
