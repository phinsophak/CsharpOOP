using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Constructor
{
    internal class Staff : Person
    {
        protected double salary;

        public Staff(double salary, string name, int age, string gender) : base(name, age, gender)
        {
            this.salary = salary;   
        }

        public void ShowStaff()
        {
            base.ShowPerson();
            Console.WriteLine($"Salary : {salary}");

        }

        public static void Mainx(string[] args)
        {
            Staff st = new Staff(500, "Sok", 19, "Male");
            st.ShowStaff();


            Staff st2 = new Staff(200, "Heng", 20, "Male");
            st2.ShowStaff();
        }
    }
}
