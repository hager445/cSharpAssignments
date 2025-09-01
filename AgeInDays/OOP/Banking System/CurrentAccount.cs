using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignments.OOP.Banking_System
{
    public class CurrentAccount: BankAccount  
    {
        public CurrentAccount(int accountNumber, int balance) : base(accountNumber, balance)
        {
           
        }
        public new void Withdraw(decimal amount)
        {
            base.Withdraw(amount);
            Console.WriteLine("from current account ");
        }
    }
}
