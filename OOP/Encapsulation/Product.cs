using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OOP.Encapsulation
{
    internal class Product
    {
        private int proId;
        private string proName;
        private string proDescription;


        //auto implement set get

        //public int ProID { get { return proId; } set { proId = value; } }
        //public string ProName { get {  return proName; } set { proName = value; } }
        //public string ProDescription { get { return proDescription; } set { proDescription = value; } }


        public void SetId(int id)
        {
            if(id < 0)
            {
                Console.WriteLine("ID must be greater than 0!");
            }
            else if(id > 100)
            {
                Console.WriteLine("ID must be less than 100!");
            }
            else
            {
                this.proId = id;
            }
            
        }
        public void SetName(string name)
        {
            bool checkChar = Regex.IsMatch(name, @"^[A-Za-z ]+$");
            if (checkChar)
            {
                if(name.Length < 4)
                {
                    Console.WriteLine("Name must be more than 4 characters!");
                }else
                {
                    this.proName = name; 
                }
            }
            else
            {
                Console.WriteLine("Name must be only character!");
            }
        }
        public void SetDesc(string desc)
        {
            bool checkDesc = Regex.IsMatch(desc, @"^[A-Za-z 0-9]+$");
            if (checkDesc)
            {
                if(desc.Length < 20)
                {
                    Console.WriteLine("Description must be more than 20 characters!");
                }
                else
                {
                    this.proDescription = desc;
                }
            }
            else
            {
                Console.WriteLine("Description should not be special character!");
            }
            
        }

        public int GetProId()
        {
            return this.proId;
        }

        public string GetProName()
        {
            return this.proName;
        }

        public string GetProDescription()
        {
            return this.proDescription;
        }

        

    }
}
