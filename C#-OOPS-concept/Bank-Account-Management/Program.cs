using System;

abstract class BankAccount
{
    public int accNo;
    public string name;
    public double bal = 0;

    public void inputData()
    {
        Console.WriteLine("Enter account no");
        accNo = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter name");
        name = Console.ReadLine();
    }

    public void displayData()
    {
        Console.WriteLine("Name " + name);
        Console.WriteLine("Account no. " + accNo);
        Console.WriteLine("Balance " + bal);
    }

    public abstract void deposit();
    public abstract void withdraw();
}

class SavingAccount : BankAccount
{
    public override void withdraw()
    {
        Console.WriteLine("Enter amount");
        int amt = int.Parse(Console.ReadLine());

        if (amt > bal)
        {
            Console.WriteLine("Insufficient balance");
        }
        else if (bal - amt < 1000)
        {
            Console.WriteLine("Balance must be more than or equal to thousand");
        }
        else
        {
            bal = bal - amt;
            Console.WriteLine("Current balance is " + bal);
        }
    }

    public override void deposit()
    {
        Console.WriteLine("Enter amount");
        int amt = int.Parse(Console.ReadLine());

        bal = bal + amt;
        Console.WriteLine("Current balance is " + bal);
    }
}

class CurrentAccount : BankAccount
{
    public override void deposit()
    {
        Console.WriteLine("Enter amount");
        int amt = int.Parse(Console.ReadLine());

        bal = bal + amt;
        Console.WriteLine("Current balance is " + bal);
    }

    public override void withdraw()
    {
        Console.WriteLine("Enter amount");
        int amt = int.Parse(Console.ReadLine());

        if (amt <= bal)
        {
            bal = bal - amt;
            Console.WriteLine("Current balance is " + bal);
        }
        else
        {
            Console.WriteLine("Cannot withdraw");
        }
    }
}

class Helloworld
{
    public static void Main(string[] args)
    {
        SavingAccount obj = new SavingAccount();
        CurrentAccount obj2 = new CurrentAccount();

        Console.WriteLine("Enter S for Saving Account and C for Current Account");

        char ch = char.ToUpper(Console.ReadKey().KeyChar);
        Console.WriteLine();

        int choice;

        while (true)
        {
            Console.WriteLine("\n1. Input customer data");
            Console.WriteLine("2. Show customer data");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Exit");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    if (ch == 'S')
                        obj.inputData();
                    else if (ch == 'C')
                        obj2.inputData();
                    else
                        Console.WriteLine("Invalid account type");
                    break;

                case 2:
                    if (ch == 'S')
                        obj.displayData();
                    else if (ch == 'C')
                        obj2.displayData();
                    else
                        Console.WriteLine("Invalid account type");
                    break;

                case 3:
                    if (ch == 'S')
                        obj.deposit();
                    else if (ch == 'C')
                        obj2.deposit();
                    else
                        Console.WriteLine("Invalid account type");
                    break;

                case 4:
                    if (ch == 'S')
                        obj.withdraw();
                    else if (ch == 'C')
                        obj2.withdraw();
                    else
                        Console.WriteLine("Invalid account type");
                    break;

                case 5:
                    return;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }
}



