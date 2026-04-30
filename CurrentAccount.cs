using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class CurrentAccount : BankAccount
    {
        public override long Withdraw(long amount)
        {
            if (balance - amount < -500)
            {
                Console.WriteLine("You have reached the maximum withdrawal limit");
            }
            else
            {
                balance -= amount;
            }
            return balance;

        }

    }
}

