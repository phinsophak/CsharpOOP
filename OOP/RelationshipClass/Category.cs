using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.RelationshipClass
{
    internal class Category
    {
        private int categoryId;
        private string categoryName;

        public Category(int catId, string catName)
        {
            this.categoryId = catId;
            this.categoryName = catName;
        }

        public override string ToString()
        {
            return categoryName;
        }

    }
}
