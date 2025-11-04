using System;
using ExceptionTask;

class Program
{
    static void Main()
    {
        try
        {
            BankAccount acc = new BankAccount("Elcan", 12, 1234);
            acc.Withdraw(120);
            acc.ShowBalance();
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            BankAccount acc1 = new BankAccount("Ali", 23, -1);
            acc1.Withdraw(-1);
            acc1.ShowBalance();

        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        try
        {
            BankAccount acc2 = new BankAccount("Asi", 45, 0);
            acc2.Withdraw(1245);
            acc2.ShowBalance();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
}