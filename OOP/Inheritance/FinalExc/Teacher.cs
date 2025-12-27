using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.Inheritance.FinalExc
{
    internal class Teacher : Staff
    {
        protected int id;
        protected string subjuctTeaching;

        public Teacher(int id, string subjuctTeaching, double salary, string name, string gender, int age) 
            : base(salary, name, gender, age)
        {
            this.id = id;
            this.subjuctTeaching = subjuctTeaching;
        }

        public void ShowTeacher()
        {
            Console.WriteLine("ID        : " + id);
            base.ShowStaff();
            Console.WriteLine("Subject Teaching : " + subjuctTeaching);
            
        }
        
        public static void Mainx(string[] args)
        {
            Student st = new Student(1, "C#", "Dara", "Male", 20);
            st.ShowStudent();

            Console.WriteLine();

            Teacher tc = new Teacher(1, "C#", 200, "Sok", "Male", 25);
            tc.ShowTeacher();

            Console.WriteLine();

            Cleaner cn = new Cleaner("Cleaner", 150, "Thry", "Male", 30);
            cn.ShowCleaner();

        }

    }
}
