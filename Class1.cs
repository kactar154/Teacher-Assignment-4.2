using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teacher_Assignment_4._2
{
    public class Student
    {
        public string StudentID { get; set; }
        public string FirstName { get; set; }
        public double Gpa { get; set; }
        public string Grade { get; set; }


        public Student(string a, string b, double c, string d)
        {
            StudentID = a;
            FirstName = b;
            Gpa = c;
            Grade = d;

        }
    }

}
