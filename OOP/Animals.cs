using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    //instance of class and static class
    internal class Animals
    {
        public string name;
        public string gender;
        public string color;

        public void ShowAnimals()
        {
            Console.WriteLine($"Name : {name} \tGender : {gender} \tColor : {color}");
        }


        //ToString Function == Return function : you need to console it
        //ToString Method is used to show data once one object.
        //We can not name ToString method in different name, only use ToString().

        public override string ToString()
        {
            return $"\nName : {name}\n" +
                $"Gender : {gender}\n" +
                $"Color  : {color}";
        }
    }
}
