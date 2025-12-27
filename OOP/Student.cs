using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Student
    {
        int id;
        string name;
        string gender;
        int age;

        internal void InputStudent()
        {
            Console.Write("Enter ID      : ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name    : ");
            name = Console.ReadLine();

            Console.Write("Enter Gender  : ");
            gender = Console.ReadLine();

            Console.Write("Enter Age     : ");
            age = int.Parse(Console.ReadLine());
        }

        internal void OutputStudent()
        {

            //Console.WriteLine($"{id}\t {name}\t {gender}\t {age}");
            Console.WriteLine("ID      : " + id);
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Gender  : " + gender);
            Console.WriteLine("Age     : " + age);
        }


        //ToString Function

        public override string ToString()
        {
            return id + "\t" + name + "\t" + gender + "\t" + age;
        }
    }
}
