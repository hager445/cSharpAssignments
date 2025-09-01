using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Banking_System
{
    public class BankAccount
    {
        public int AccountNumber;
        public int Balance;
        public BankAccount(int accountNumber, int balance)
        {
            this.AccountNumber = accountNumber;
            this.Balance = balance;
        }
        public virtual void Withdraw(decimal amount)
        { 
            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance.");
                return;

            }
            Console.WriteLine($"Withdrew {amount} from account {AccountNumber}. New balance is {Balance - amount}.");
            Console.WriteLine("from Bnak account ");


        }

    }
}
