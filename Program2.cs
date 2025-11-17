using System;
using System.Collections.Generic;

class BankAccount
{
    public int AccountNumber;
    public string HolderName;
    public double Balance;

    public BankAccount(int accNo, string holder, double balance)
    {
        AccountNumber = accNo;
        HolderName = holder;
        Balance = balance;
    }

    public virtual void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine("Amount Deposited Successfully!");
    }

    public virtual void Withdraw(double amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine("Insufficient Balance!");
        }
        else
        {
            Balance -= amount;
            Console.WriteLine("Amount Withdrawn Successfully!");
        }
    }

    public virtual void DisplayAccount()
    {
        Console.WriteLine("\n--- Account Details ---");
        Console.WriteLine("Account Number: " + AccountNumber);
        Console.WriteLine("Holder Name: " + HolderName);
        Console.WriteLine("Balance: " + Balance);
    }
}

class SavingsAccount : BankAccount
{
    public SavingsAccount(int accNo, string holder, double bal)
        : base(accNo, holder, bal) { }

    public override void Withdraw(double amount)
    {
        if (Balance - amount < 500)
        {
            Console.WriteLine("Minimum Balance of 500 must be maintained!");
        }
        else
        {
            base.Withdraw(amount);
        }
    }

    public override void DisplayAccount()
    {
        Console.WriteLine("\n[Savings Account]");
        base.DisplayAccount();
    }
}

class CurrentAccount : BankAccount
{
    public CurrentAccount(int accNo, string holder, double bal)
        : base(accNo, holder, bal) { }

    public override void Withdraw(double amount)
    {
        if (Balance - amount < 0)
        {
            Console.WriteLine("Overdraft not allowed!");
        }
        else
        {
            base.Withdraw(amount);
        }
    }

    public override void DisplayAccount()
    {
        Console.WriteLine("\n[Current Account]");
        base.DisplayAccount();
    }
}

class Program2
{
    static void Main(string[] args)
    {
        List<BankAccount> accounts = new List<BankAccount>();

        while (true)
        {
            Console.WriteLine("\n======= BANK MENU =======");
            Console.WriteLine("1. Create Savings Account");
            Console.WriteLine("2. Create Current Account");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Display Account");
            Console.WriteLine("6. Exit");
            Console.Write("Enter choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Enter Account Number: ");
                    int sAcc = int.Parse(Console.ReadLine());
                    Console.Write("Enter Holder Name: ");
                    string sName = Console.ReadLine();
                    Console.Write("Enter Initial Balance: ");
                    double sBal = double.Parse(Console.ReadLine());
                    accounts.Add(new SavingsAccount(sAcc, sName, sBal));
                    Console.WriteLine("Savings Account Created!");
                    break;

                case 2:
                    Console.Write("Enter Account Number: ");
                    int cAcc = int.Parse(Console.ReadLine());
                    Console.Write("Enter Holder Name: ");
                    string cName = Console.ReadLine();
                    Console.Write("Enter Initial Balance: ");
                    double cBal = double.Parse(Console.ReadLine());
                    accounts.Add(new CurrentAccount(cAcc, cName, cBal));
                    Console.WriteLine("Current Account Created!");
                    break;

                case 3:
                    Console.Write("Enter Account Number: ");
                    int dAcc = int.Parse(Console.ReadLine());
                    BankAccount dAccount = accounts.Find(a => a.AccountNumber == dAcc);

                    if (dAccount == null)
                        Console.WriteLine("Account Not Found!");
                    else
                    {
                        Console.Write("Enter Amount to Deposit: ");
                        double damt = double.Parse(Console.ReadLine());
                        dAccount.Deposit(damt);
                    }
                    break;

                case 4:
                    Console.Write("Enter Account Number: ");
                    int wAcc = int.Parse(Console.ReadLine());
                    BankAccount wAccount = accounts.Find(a => a.AccountNumber == wAcc);

                    if (wAccount == null)
                        Console.WriteLine("Account Not Found!");
                    else
                    {
                        Console.Write("Enter Amount to Withdraw: ");
                        double wamt = double.Parse(Console.ReadLine());
                        wAccount.Withdraw(wamt);
                    }
                    break;

                case 5:
                    Console.Write("Enter Account Number: ");
                    int pAcc = int.Parse(Console.ReadLine());
                    BankAccount pAccount = accounts.Find(a => a.AccountNumber == pAcc);

                    if (pAccount == null)
                        Console.WriteLine("Account Not Found!");
                    else
                        pAccount.DisplayAccount();
                    break;

                case 6:
                    Console.WriteLine("Thank you for using Bank System!");
                    return;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }
}
