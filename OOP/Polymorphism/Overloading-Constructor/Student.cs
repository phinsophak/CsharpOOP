using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Polymorphism.Overloading_Constructor
{
    internal class Student
    {
        public int Id;
        public string name;
        public int age;
        public string gender;
        public string address;
        public Student()
        {
            this.Id = 0;
            this.name = "Unknown";
            this.age = 0;
            this.gender = "Unknown";
            this.address = "Unknown";
        }
        public Student(int id, string name)
        {
            this.Id = id;
            this.name = name;
        } 
        public Student(int id, string name, int age, string gender, string address)
        {
            this.Id = id;
            this.name = name;
            this.age = age;
            this.gender = gender;
            this.address = address;
        }
        public override string ToString()
        {
            return "ID       : " + Id +"\nName    : " + name + "\n" + "Age       : " + age + "\n" + "Gender   : " + gender + "\n" + "Location  : " + address;
        }


        public static void Mainx(string[] args)
        {
            Student stu = new Student();
            Console.WriteLine(stu);

            Console.WriteLine();
            Student s = new Student(1, "Sok");
            Console.WriteLine(s);
            Console.WriteLine();
            Student s2 = new Student(1, "Heng", 20, "Male", "PP");
            Console.WriteLine(s2);
        }
    }
}
