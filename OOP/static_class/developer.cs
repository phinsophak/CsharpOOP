using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.static_class
{
    internal class developer
    {
        public static string name;
        public static string gender;
        public static string skill;
        public static string fav_skill;

        public static void ShowDeveloper()
        {
            name = "Sophak";
            gender = "Male";
            skill = "Web Development";
            fav_skill = "C#";

            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Gender : {gender}");
            Console.WriteLine($"Skills : {skill}");
            Console.WriteLine($"Favorite Skill : {fav_skill}");
        }

        //public static void Main(string[] args)
        //{
        //    ShowDeveloper();
        //}

        public void ShowSkill()
        {
            Console.WriteLine("My favorite skill is C#, HTML, CSS, JavaScript");
        }
    }
}
