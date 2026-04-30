using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal abstract class Employee
    {
     
        public Employee(string n,int s) {
        Name = n;
            Salary = s;
        }
        protected string Name;
        protected int Salary;

        public abstract double CalculateBonus();
        
        
        public void DisplayInfo()
        {
            Console.WriteLine($"name is : {Name} and his salary is {Salary}");
        }
        }
    }

