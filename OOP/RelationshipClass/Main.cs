using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.RelationshipClass
{
    internal class Mains
    {
        static void Mainx(string[] args)
        {

            //way1
            Category cat = new Category(1, "Coffee");
            Products pro = new Products(1, "Ice Latte", 2, 2.5, cat);

            Console.WriteLine(pro);

            //way2

            Console.WriteLine();
            Products pro2 = new Products(2, "Sting", 2, 1.0, new Category(2, "Beverage"));
            Console.WriteLine(pro2);



            
        }
    }
}
