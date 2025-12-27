using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.StudentManagement
{
    internal class Address
    {
        public string commune;
        public string district;
        public string province;

        public Address(string commune, string district, string province)
        {
            this.commune = commune;
            this.district = district;
            this.province = province;
        }

        public override string ToString()
        {
            return province;
        }
    }
}
