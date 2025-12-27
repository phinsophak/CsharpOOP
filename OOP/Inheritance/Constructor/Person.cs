using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Constructor
{
    internal class Person
    {
        protected string name;
        protected int age;
        protected string gender;


        public Person(string name, int age, string gender)
        {
            this.name = name;
            this.age = age;
            this.gender = gender;
        }

        public void ShowPerson()
        {
            Console.WriteLine($"Name   : {this.name}");
            Console.WriteLine($"Age    : {this.age}");
            Console.WriteLine($"Gender : {this.gender}");
        }
    }
}
