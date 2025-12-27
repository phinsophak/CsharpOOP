using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.FinalExc
{
    internal class Person
    {
        protected string name;
        protected string gender;
        protected int age;

        public Person(string name, string gender, int age)
        {
            this.name = name;
            this.gender = gender;
            this.age = age;
        }

        public void ShowPerson()
        {
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Gender  : " + gender);
            Console.WriteLine("Age     : " + age);
        }
    }
}
