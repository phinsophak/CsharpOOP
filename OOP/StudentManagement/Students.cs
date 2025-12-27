using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.StudentManagement
{
    internal class Students
    {
        public int studentId;
        public string studentName;
        public int age;
        public Teacher teacher;
        public double gpa;
        public Address Address;

        public Students(int stuId, string stuname, int stuage, Teacher teacher, double gpa, Address address) 
        {
            this.studentId = stuId;
            this.studentName = stuname;
            this.age = stuage;
            this.teacher = teacher;
            this.gpa = gpa;
            this.Address = address;
        }

        public void Output()
        {
            Console.WriteLine("\n--------------> Student Management <------------------\n");
            Console.WriteLine($"Student ID     : {studentId}");
            Console.WriteLine($"Student Name   : {studentName}");
            Console.WriteLine($"Student Age    : {age}");
            Console.WriteLine($"GPA            : {gpa}");
            Console.WriteLine($"Subject        : {this.teacher.subject.subjectName}");
            Console.WriteLine($"Teacher        : {this.teacher.teacherName}");
            Console.WriteLine($"Province       : {this.Address.province}");
        }
    }
}
