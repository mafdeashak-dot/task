using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SavingsAccount : BankAccount
    {
        public override long Withdraw(long amount)
        {
            if (balance-amount < 100)
            {
                Console.WriteLine("Cannot withdraw: you must keep a minimum balance of 100");
            }
            else
            {
                balance -= amount;
            }
            return balance;

        }

    }
}
