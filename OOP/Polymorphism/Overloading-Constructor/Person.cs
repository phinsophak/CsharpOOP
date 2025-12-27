using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Polymorphism.Overloading_Constructor
{
    internal class Person
    {
        public int Id;
        public string name;
        public string gender;
        public int age;
        public string location;
        public double salary;

        public Person()
        {
            this.Id = 1;
            this.name = "Sok";
            this.gender = "Male";
            this.age = 20;
            this.location = "Phnom Penh";
            this.salary = 200;
        }

        public Person(int id, string name, string gender, int age, string location,  double salary)
        {
            
            this.Id = id;
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.location = location;
            this.salary = salary;
        }

        public void Input()
        {
            Console.Write("Input ID        : ");
            Id = int.Parse(Console.ReadLine());

            Console.Write("Input Name      : ");
            name = Console.ReadLine();

            Console.Write("Input Gender    : ");
            gender = Console.ReadLine();

            Console.Write("Input Age       : ");
            age = int.Parse(Console.ReadLine());

            Console.Write("Input Location  : ");
            location = Console.ReadLine();

            Console.Write("Input Salary    : ");
            salary = double.Parse(Console.ReadLine());

            

        }


        public override string ToString()
        {
            return $"ID        : {Id}\n" +
                   $"Name      : {name}\n" +
                   $"Gender    : {gender}\n" +
                   $"Age       : {age}\n" +
                   $"Location  : {location}\n" +
                   $"Salary    : {salary}";
        }
        public static void Main(string[] args)
        {
            Person person = new Person();
            person.Input();
            Console.WriteLine(person.ToString());

            Console.WriteLine();
            Person person2 = new Person(1,"Dara", "Male",20, "BMC", 200);
            Console.WriteLine(person2.ToString());

        }
    }
}
