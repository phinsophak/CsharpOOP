using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.FinalExc
{
    internal class Staff : Person
    {
        protected double salary;
        public Staff(double salary, string name, string gender, int age) : base(name, gender, age)
        {
            this.salary = salary;
        }

        public void ShowStaff()
        {
            base.ShowPerson();
            Console.WriteLine("Salary  : " + salary);
        }
    }
}
