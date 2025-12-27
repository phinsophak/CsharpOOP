using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.Hierarchical
{
    internal class Dog : Animals
    {
        public string color;

        public Dog(string color, string name, string sex) : base(name, sex)
        {
            this.color = color;
        }

        public void ShowDog()
        {
            base.Show();
            Console.WriteLine("Color : " + color);
        }


    }
}
