using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class BankAccount
    {
private int account_number;
protected long  balance;


        public void Deposit(long  amount)
        {
            balance += amount;
        }
        public virtual long  Withdraw(long  amount)
        {
            if (amount > balance)
            {
                Console.WriteLine("balance not enough");
            }
            else { 
                balance -= amount;
        }
            return balance;

        }


    }
}
