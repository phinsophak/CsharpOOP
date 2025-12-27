using OOP.constructor;
using OOP.Encapsulation;
using OOP.static_class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP  //name of folder



    //==============> OOP <================
    //There are four types of oop
    //1. Encapsulation
    //2. Inheritance
    //3. Polymorphism
    //4. Abstraction

    
    
    //=========> Advantages of using OOP <=========
    //reuse code
    //scalable
    //good structure
    //easy to fix error
    //clean code



    //===============> accessing Modifier <================

    //private
    //protected
    //public
    //internal
    //private protected
    //protected internal


    //private and protected is only used in the same classs

{
    internal class Program
    {
        //int n;
        //string name;
        //string gender;
        //void greeting()
        //{
        //    Console.WriteLine("Hello World!");
        //}

        //int sum()
        //{
        //    return 20 + 30;
        //}

        //string info()
        //{
        //    return "I am Phak";
        //}
        static void Mainx(string[] args)
        {

            //--------------> instance of class or create object <---------------
            //Syntax : nameofclass objname = new nameofclass();
            //Program p = new Program();
            //p.n = 20;
            //p.name = "Dara";
            //p.sum();
            //p.greeting();
            //p.info();


            //Console.WriteLine("Sum : " + p.sum());
            //Console.WriteLine("Value of n = " + p.n);
            //Console.WriteLine(p.info());


            //Vehicle car = new Vehicle();

            //car.model = "Toyota";
            //car.year = 2025;
            //car.price = 35000;
            //car.start();
            //Console.WriteLine("Model : " + car.model);
            //Console.WriteLine("Year  : " + car.year);
            //Console.WriteLine("Price : " + car.price);
            //car.stop();



            //Test1 obj1 = new Test1();

            //Console.WriteLine("\n--------> Object 1 <---------");
            //obj1.Input();
            //obj1.Output();

            //Test1 obj2 = new Test1();
            //Console.WriteLine("\n--------> Object 2 <---------");
            //obj2.Input();
            //obj2.Output();


            //Student st = new Student();

            //st.InputStudent();
            //st.OutputStudent();
            //Console.WriteLine(st);




            //-------> instance of class == create object <---------
            //Animals animals = new Animals();
            //animals.name = "Cat";
            //animals.gender = "Male";
            //animals.color = "Write";

            //Console.WriteLine(animals.name);
            //Console.WriteLine(animals.gender);
            //Console.WriteLine(animals.color);

            //animals.ShowAnimals();
            //Console.WriteLine(animals);
            //Console.WriteLine(animals.ToString());






            //-----------> Static Class <------------
            //need not create object

            //to call static class
            //className.Method or Properties;
            //developer.ShowDeveloper();
            //developer.name = "Phaker";
            //Console.WriteLine(developer.name);

            //developer dev = new developer();
            //dev.ShowSkill();




            //--------> Constructor <---------
            //--------------------> Default Constructor <----------------------
            //staff st = new staff();
            //staff st2 = new staff();



            //st.CreateStuff();


            //st2.showStaff();

            //test test = new test();
            //test.Test();





            //-------------------> Parameterized Constructor <--------------------

            //parameterized conParam = new parameterized(1, "Heng", "heng123@gmial.com", "123454434","NormalUser");

            //Console.WriteLine();
            //Console.WriteLine(conParam);

            //int id, age;
            //string name, gender, address;

            //Console.Write("Input Person ID       : ");id = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Input Person Name     : ");name = Console.ReadLine();
            //Console.Write("Input Person Gender   : ");gender = Console.ReadLine();
            //Console.Write("Input Person Age      : ");age = int.Parse(Console.ReadLine());
            //Console.Write("Input Person Address  : ");address = Console.ReadLine();



            //personConParam ps = new personConParam(id, name, gender, age, address);

            //Console.WriteLine(ps);

            //ps.OutPut();




            //----------------> Encapsulation <----------------

            //Product pro = new Product();
            //pro.ProID = 1;
            //pro.ProName = "Sting";
            //pro.ProDescription = "String";

            //Console.WriteLine(pro.ProID);
            //Console.WriteLine(pro.ProName);
            //Console.WriteLine(pro.ProDescription);


            Console.ReadKey();

        }
    }
}

//===========> Note <===========
/*
 if properties have accessing modifier like public, private, internal..., we need create object but not always.

 if properties have no or (start with "static"), we need not create object.

 if properties have both accessing modifier and static we need not create object.
 
 
=============> Constructor <================

is a specail function 

it's name is always the same as class's name    ex: ClassName: students  Constructor is also : students;

construction automaticly execute when you create object, you need not call it


=============>Types of Constructor : <===============
1. default constructor
2. parameterized constructor
 
 */
