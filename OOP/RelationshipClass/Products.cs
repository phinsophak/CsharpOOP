using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.RelationshipClass
{
    internal class Products
    {
        private int productID;
        private string productName;
        private int qty;
        private double price;
        private Category category;

        public Products(int proId, string proName, int qty, double price , Category category)
        {
            this.productID = proId;
            this.productName = proName;
            this.qty = qty;
            this.price = price;
            this.category = category;
        }

        public override string ToString()
        {
            return $"Product ID  : {productID}\n" +
                $"Product Name : {productName}\n" +
                $"Qauntity   : {qty}\n" +
                $"Price      : {price}\n" +
                $"Category Name : {category}";
        }
    }
}
