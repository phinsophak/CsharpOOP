using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.FinalExc
{
    internal class Student : Person
    {
        protected int Id;
        protected string subject;

        public Student(int id, string subject, string name, string gender, int age) : base(name,  gender, age)
        {
            this.Id = id;
            this.subject = subject;
        }

        public void ShowStudent()
        {
            Console.WriteLine("Id       : " + Id);
            base.ShowPerson();
            Console.WriteLine("Subject  : " + subject);
        }
    }
}
