using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Test1
    {
        public int x;
        public int y;
        public int z;

        public void Input()
        {
            Console.WriteLine("--------> Function Input <---------\n");
            Console.Write("Enter x : ");
            x = int.Parse(Console.ReadLine());
            Console.Write("Enter y : ");
            y = int.Parse(Console.ReadLine());
            Console.Write("Enter z : ");
            z = int.Parse(Console.ReadLine());
            
        }

        public void Output()
        {
            Console.WriteLine("---------> Output Function <-----------");
            Console.WriteLine("Value of x : " + x);
            Console.WriteLine("Value of y : " + y);
            Console.WriteLine("Value of z : " + z);
        }
    }
}
