using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Vehicle
    {
        //dataMember
        public string model;
        public int year;
        public int price;

        public void start()
        {
            Console.WriteLine("Vehicle is Starting!");
        }

        public void stop()
        {
            Console.WriteLine("Vehicle is stopping!");
        }
    }
}
