using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance
{
    class Person
    {
        protected string name;
        protected int age;
        protected string gender;

        
    }

    class Teacher : Person
    {
        private int id;
        private string job;
        private double salary;

        //protected void ShowID()
        //{
        //    Console.WriteLine("ID   : " + id);
        //}
        //protected void ShowName()
        //{
        //    Console.WriteLine("Name   : " + base.name);
        //}
        //protected void ShowGender()
        //{
        //    Console.WriteLine("Gender  : " + base.gender);
        //}
        //protected void ShowAge()
        //{
        //    Console.WriteLine("Age  : " + base.age);
        //}

        //protected void ShowJob()
        //{
        //    Console.WriteLine("Job   : " + job);
        //}
        //protected void ShowSalary()
        //{
        //    Console.WriteLine("Salary   : " + salary);
        //}
          
        
        protected void Optput()
        {
            Console.WriteLine("ID       : " + id);
            Console.WriteLine("Name     : " + base.name);
            Console.WriteLine("Gender   : " + base.gender);
            Console.WriteLine("Age      : " + base.age);
            Console.WriteLine("Job      : " + job);
            Console.WriteLine("Salary   : " + salary);
        }

        
        protected void Input()
        {
            Console.Write("Input id       : ");
            id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Input Name     : ");
            base.name = Console.ReadLine();
            Console.Write("Input Gender   : ");
            base.gender = Console.ReadLine();
            Console.Write("Input Age      : ");
            base.age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Input Job      : ");
            job = Console.ReadLine();
        }


        public override string ToString()
        {
            return $"Id        : {id}\n" +
                   $"Name      : {base.name}\n" +
                   $"Gender    : {base.gender}\n" +
                   $"Age       : {base.age}\n" +
                   $"Job       : {job}\n" +
                   $"Salary    : {salary}";
        }
        public static void Mainx(string[] args)
        {
            
            Teacher tc = new Teacher();

            tc.Input();
            tc.Optput();

            
        }
    }
}
