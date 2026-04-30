
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            student c1 = new student("mafde",18,100);
            c1.display_info();

            BankAccount b1= new BankAccount();
            b1.Deposit(100000);
            
            Console.WriteLine(b1.Withdraw(100));
            BankAccount b2 = new SavingsAccount();
            Console.WriteLine(b2.Withdraw(100));



            Employee e = new Manager("mafde",1000);
            Console.WriteLine(e.CalculateBonus());

            Employee e1 = new Developer("mafde", 1000);
            Console.WriteLine(e1.CalculateBonus());

            e.DisplayInfo();
             e1.DisplayInfo();
        }
    }
}