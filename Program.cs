using System;

namespace MITStudentApplicationDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            // create an MITStudent object
            MITStudent student1 = new MITStudent();
            student1.StudentID = 123;
            student1.StudentName = "John";
            student1.CourseName = "Master of Data Analysis";

            //use constructors to create objects
            MITStudent student2 = new MITStudent(111, "Lisa", "Master Of Computer Science");
            MITStudent student3 = new MITStudent(222, "Lion");
            Console.WriteLine("Student 1 information:");
            student1.DisplayInformation();
            Console.WriteLine("Student 2 information:");
            student2.DisplayInformation();
            Console.WriteLine("Student 3 information:");
            student3.DisplayInformation();

            
        }
    }
}
