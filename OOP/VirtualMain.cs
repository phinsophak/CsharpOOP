using OOP.Encapsulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class VirtualMain
    {
        static void Mainx(string[] args)
        {
            int id;
            string name;
            string desc;

            Console.Write("Enter ID          : ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name        : ");
            name = Console.ReadLine();

            Console.Write("Enter Description : ");
            desc = Console.ReadLine();
            Product pro = new Product();
            pro.SetId(id);
            pro.SetName(name);
            pro.SetDesc(desc);



            Console.WriteLine("Product ID          : " + pro.GetProId());
            Console.WriteLine("Product Name        : " + pro.GetProName());
            Console.WriteLine("Product Description : " + pro.GetProDescription());
        }
    }
}
