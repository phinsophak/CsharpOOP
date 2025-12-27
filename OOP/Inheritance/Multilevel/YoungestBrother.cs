using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Multilevel
{
    //2nd child class
    internal class YoungestBrother : YoungerBrother
    {
        public void Student()
        {
            Console.WriteLine("Student       : from 2nd child class");
        }
        public static void Mainx(string[] args)
        {
            YoungestBrother ysb = new YoungestBrother();
            
            ysb.Computer();
            ysb.Phone();
            ysb.Book();
            ysb.Moto();
            ysb.Student();

        }
    }
}
