using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Manager: Employee
    {
       public Manager(string n, int s): base( n , s) {
        }
        public override double CalculateBonus()
        {
            return  Salary * .15;
        }



    }
}
