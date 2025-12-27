using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Hierarchical
{
    internal class Animals
    {
        protected string name;
        protected string sex;

        public Animals(string name, string sex)
        {
            this.name = name;
            this.sex = sex;
        }

        public void Show()
        {
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Gender  : " + sex);
        }
        
    }
}
