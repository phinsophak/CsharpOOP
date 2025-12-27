using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Multilevel
{
    //Parent Class
    internal class OlderBrother
    {
        protected void Phone()
        {
            Console.WriteLine("Phone        : from parent class");
        }
        protected void Computer()
        {
            Console.WriteLine("Computer     : from parent class");
        }
    }
}
