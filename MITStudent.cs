using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MITStudentApplicationDemo
{
    class MITStudent
    {
        // data field
        private int studentID;
        private string studentName;
        private string courseName;
        // properties
        public int StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }
        public string StudentName
        {
            get { return studentName; }
            set { studentName = value; }
        }
        public string CourseName {
            get { return courseName; }
            set { if (value.Length > 30)
                    Console.WriteLine("Course name is too long");
                else
                    courseName = value;
                 }
        }
        // construtors
        public MITStudent()
        {
        }
        public MITStudent(int id , string name, string course)
        {
            studentID = id;
            studentName = name;
            courseName = course;
        }
        public MITStudent(int id, string name)
        {
            studentID = id;
            studentName = name;
            courseName = "Master of Data Analysis";
        }
        // methods
        public void DisplayInformation()
        {
            Console.WriteLine("Student ID is {0},  Student name is {1} and course name is {2}", studentID, studentName, courseName);
        }
    }
}
