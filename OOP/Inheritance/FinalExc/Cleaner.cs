using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.FinalExc
{
    internal class Cleaner : Staff
    {
        protected string job;

        public Cleaner(string job,double salary, string name, string gender, int age) : base(salary, name, gender , age)
        {
            this.job = job;
        }

        public void ShowCleaner()
        {
            base.ShowStaff();
            Console.WriteLine("Position : " + job);
        }
    }
}
