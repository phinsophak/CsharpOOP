using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance
{
    class Animals
    {
        protected string name;
        protected string color;
        protected string gender;

    }

    class Cats : Animals
    {

        protected void Sound()
        {
            Console.WriteLine("Sound : Moew");
        }
        protected void ShowName()
        {
            Console.WriteLine("Name : " + base.name);
        }
        protected void ShowColor()
        {
            Console.WriteLine("Color : " + base.color);
        }

        public static void Mainx(string[] args)
        {
            Cats ct = new Cats();
            ct.name = "Chmar";
            ct.color = "White";

            ct.Sound();
            ct.ShowName();
            ct.ShowColor();
        }
    }
}

//base keyword is use to process to datamember without create object
//Cats ct = new Cats();
//ct  === base
