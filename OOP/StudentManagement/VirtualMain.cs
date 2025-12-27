using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.StudentManagement
{
    internal class VirtualMain
    {
        static void Mainx(string[] args)
        {
            Students stu1 = new Students(1, "Dara", 20, new Teacher(1, "Heng", 200, new Subjects(1, "C#")), 3.1, new Address("PP", "PP", "PP"));
            stu1.Output();
        }
       
    }
}
