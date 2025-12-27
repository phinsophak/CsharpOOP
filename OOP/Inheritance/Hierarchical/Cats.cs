using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Hierarchical
{
    internal class Cats : Animals
    {
        private string color;


        public Cats(string color, string name, string sex) : base(name, sex)
        {
            this.color = color;
        }

        public void ShowCat()
        {
            base.Show();
            Console.WriteLine("Color : " + color);
        }

        public static void Mainx(string[] args)
        {
            Cats cat = new Cats("White", "Cat", "Male");
            cat.ShowCat();

            Console.WriteLine();

            Dog dog = new Dog("Black", "Dog", "Male");
            dog.ShowDog();


        }

        
    }
}
