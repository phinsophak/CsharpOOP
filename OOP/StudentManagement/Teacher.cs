using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.StudentManagement
{
    internal class Teacher
    {
        public int teacherId;
        public string teacherName;
        public double salary;
        public Subjects subject;

        public Teacher(int teacherId, string teacherName, double salary, Subjects subject)
        {
            this.teacherId = teacherId;
            this.teacherName = teacherName;
            this.salary = salary;
            this.subject = subject;
        }

    }
}
