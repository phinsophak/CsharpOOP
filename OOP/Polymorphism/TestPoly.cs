using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Polymorphism
{
    internal class TestPoly
    {
        //static void Area()
        //{
        //    double r = 10.5;
        //    double pi = 3.14;

        //    Console.WriteLine("Area    : " + Math.Pow(r,2) * pi);
        //}
        //static void Area(double w, double h)
        //{
        //    double result;
        //    result = w * h;
        //    Console.WriteLine("Area    : " + result);  
        //}

        //static double Area(double w, int h)
        //{
        //    return (w * h);
        //}



        //------------------> Person <-----------------------

        static void Person()
        {
            Console.WriteLine("ID       : 001");
            
        }
        static void Person(string name, string gender)
        {
            Console.WriteLine("Name    : " + name);
            Console.WriteLine("Gender  : " + gender);
        }
        static void Person(int age, string address)
        {
            Console.WriteLine("Age     : " + age);
            Console.WriteLine("Address : " + address);
        }

        static string Person(string job)
        {
            return job;
        }

        static double Person(double salary)
        {
            return salary;
        }
        public static void Mainx(string[] args)
        {
            //Area();
            //Area(2.3, 5.5);
            //Console.WriteLine("Area    : " + Area(2.3, 4));

            Person();
            Person("Sok", "Male");
            Person(19, "Phnom Penh");
            Console.WriteLine("Job     : " + Person("Web Developer"));
            Console.WriteLine("Salary  : " + Person(150));
        }


    }
}
