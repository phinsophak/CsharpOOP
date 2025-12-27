using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance
{
    //Inheritance has 5 types
    //1. sigle inheritance
    //2. multilevel
    //3. Hierarchical 
    //4. Mutiple 
    //5. Hybrid


    //parents class
    internal class Students
    {
        protected int number;
        protected string username;
    }

    class ChildClass : Student
    {
        ChildClass ch = new ChildClass();
        //ch.username;
    }
}
