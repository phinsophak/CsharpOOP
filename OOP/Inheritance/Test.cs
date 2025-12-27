using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance
{
    internal class Test
    {
        protected string username;
        protected string password;
    }

    class Test2 : Test
    {
        static void Mainx(string[] args)
        {
            Test2 ts = new Test2();
            ts.username = "sok";
            ts.password = "1111";
        }
    }
}
