using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    internal class personConParam
    {
        public int id;
        public string name;
        public string gender;
        public int age;
        public string address;

        public personConParam(int id, string name, string gender, int age, string address)
        {
            this.id = id;
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.address = address;
        }

        public void OutPut()
        {
            Console.WriteLine("\n---------> Person Info <---------\n");
            Console.WriteLine($"Person ID     : {id}");
            Console.WriteLine($"Person Name   : {name}");
            Console.WriteLine($"Person Gender : {gender}");
            Console.WriteLine($"Person Age    : {age}");
            Console.WriteLine($"Person Address: {address}");
        }

        public override string ToString()
        {
            //return id + "\n" + name + "\n" + gender + "\n" + age + "\n" + address;
            return $"Person ID      : {id}\n" +
                   $"Person Name    : {name}\n" +
                   $"Person Gender  : {gender}\n" +
                   $"Person Age     : {age}\n" +
                   $"Person Address : {address}"; 
        }



    }
}
