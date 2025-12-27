using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Multilevel
{

    //1st Child Class
    internal class YoungerBrother : OlderBrother
    {
        protected void Moto()
        {
            Console.WriteLine("Motobike      : from 1st child class");
        }
        protected void Book()
        {
            Console.WriteLine("Power         : from 1st child class");
        }
    }
}
