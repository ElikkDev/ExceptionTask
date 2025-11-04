using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExceptionTask
{
    public class BankAccount
    {
        public int Id { get; set; }
        public string Owner { get; set; }

        public decimal Balance { get; set; }

        public BankAccount(string owner, int id, decimal balance)
        {
            if (string.IsNullOrEmpty(owner))
            {
                throw new InvalidOwnerException("Cannot be null or empty");
            }


            Owner = owner;
            Id = id;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            if (amount < 0)
            {
                throw new InvalidDepositException("Cannot be negative amount");
            }

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if(amount < 0)
            {
                throw new InvalidWithdrawException("Cannot be negative amount");
            }

            if (amount > Balance)
            {
                throw new InsufficientFundsException("Cannot be greater than balance");
            }

            Balance -= amount;
        }   

        public void ShowBalance()
        {
            Console.WriteLine($"Current balance :{Balance}");
        }
    }
}
