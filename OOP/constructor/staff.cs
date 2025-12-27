using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    internal class staff
    {
        public string name;
        public int age;
        public string position;
        public double salary;
        public string location;
        
        //constructor

        //default : is used to set value as default.
        public staff()
        {
            this.name = "Unknown";
            this.age = 0;
            this.position = "Unknown";
            this.salary = 0;
            this.location = "Unknown";
        }

        public void CreateStuff()
        {
            Console.Write("Enter Name    : ");
            name = Console.ReadLine();
            Console.Write("Enter age     : ");
            age = int.Parse(Console.ReadLine());
            Console.Write("Enter Position : ");
            position = Console.ReadLine();
            Console.Write("Enter Salary   : ");
            salary = double.Parse(Console.ReadLine());
            Console.Write("Enter Location : ");
            location = Console.ReadLine();
            showStaff();
        }

        public void showStaff()
        {
            Console.WriteLine($"Name   : {this.name}");
            Console.WriteLine($"Age    : {this.age}");
            Console.WriteLine($"Position : {this.position}");
            Console.WriteLine($"Salary : {this.salary}");
            Console.WriteLine($"Location : {this.location}");
        }


    }
}
