
using System;

class BankAccount
{
    protected int custId;
    protected string custName;
    protected string city;
    protected string accountNo;
    protected double balance;

    public void inputData()
    {
        Console.Write("Enter Customer ID: ");
        custId = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        custName = Console.ReadLine();

        Console.Write("Enter City: ");
        city = Console.ReadLine();

        Console.Write("Enter Account Number: ");
        accountNo = Console.ReadLine();

        Console.Write("Enter Initial Balance: ");
        balance = Convert.ToDouble(Console.ReadLine());
    }

    public void displayData()
    {
        Console.WriteLine("\n--- Customer Details ---");
        Console.WriteLine("Customer ID: " + custId);
        Console.WriteLine("Name: " + custName);
        Console.WriteLine("City: " + city);
        Console.WriteLine("Account Number: " + accountNo);
        Console.WriteLine("Balance: " + balance);
    }

    public void deposit()
    {
        Console.Write("Enter deposit amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Amount deposited successfully!");
        }
        else
        {
            Console.WriteLine("Invalid amount!");
        }
    }

    public virtual void withdraw()
    {
        Console.Write("Enter withdrawal amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful!");
        }
        else
        {
            Console.WriteLine("Insufficient balance!");
        }
    }
}

class SavingAccount : BankAccount
{
    public override void withdraw()
    {
        Console.Write("Enter withdrawal amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        if (amount > 0 && balance - amount >= 1000)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful!");
        }
        else
        {
            Console.WriteLine("Minimum balance of 1000 must be maintained!");
        }
    }
}

class Program
{
    static void Main()
    {
        SavingAccount account = new SavingAccount();

        account.inputData();

        int choice;

        do
        {
            Console.WriteLine("\n--- BANK MENU ---");
            Console.WriteLine("1. Show Customer Data");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    account.displayData();
                    break;

                case 2:
                    account.deposit();
                    break;

                case 3:
                    account.withdraw();
                    break;

                case 0:
                    Console.WriteLine("Thank you!");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

        } while (choice != 0);
    }
}
