using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.constructor
{
    internal class parameterized
    {
        public int id;
        public string name;
        public string email;
        public string password;
        public string role;

        public parameterized(int id, string name, string email, string password, string role)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.password = password;
            this.role = role;
        }

        public override string ToString()
        {
            return id + "\t" + name + "\t" + email + "\t" + password + "\t" + role;
        }
    }
}
