using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Banking_System
{
    public class SavingAccount : BankAccount
    {
        public int InterestRate;
        public SavingAccount(int interestRate, int accountNumber, int balance) : base( accountNumber,  balance)  
        {
            InterestRate = interestRate;
        }
        public override void Withdraw(decimal amount)
        {
            base.Withdraw(amount);
            Console.WriteLine("from saving account ");

        }
    }
}
