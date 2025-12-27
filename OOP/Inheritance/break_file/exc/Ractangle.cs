using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.break_file.exc
{
    internal class Ractangle : Shape
    {
        public void InputHeight()
        {
            Console.Write("Input Height   : ");
            base.height = int.Parse(Console.ReadLine());
        }
        public void InputWidth()
        {
            Console.Write("Input Width    : ");
            base.width = int.Parse(Console.ReadLine());
        }
        public void ShowWidth()
        {
            Console.WriteLine("Width  : " + base.ShowWidth());
        }
        public void ShowHeight()
        {
            Console.WriteLine("Height : " + base.ShowHeight());
        }

        public int Find()
        {
            return base.width * base.height;
        }


        public static void Mainx(string[] args)
        {
            Ractangle rt = new Ractangle();
            rt.InputWidth();
            rt.InputHeight();
            rt.ShowWidth();
            rt.ShowHeight();
            Console.WriteLine(rt.Find());
        }
    }
}
