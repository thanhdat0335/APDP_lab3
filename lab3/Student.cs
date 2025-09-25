using System;
using System;

namespace Lab3
{
    public class Student
    {




        public int StudentID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public DateTime EnrollmentDate { get; set; }

        public static int TotalStudent { get; set; } = 0;

        public Student()
        {
            StudentID = StudentID;
            FirstName = "FirstName";
            LastName = "LastName";
            DateOfBirth = null;
            EnrollmentDate = DateTime.Now;
            TotalStudent++;
        }
        public Student(int studentID, string firstName, string lastName, DateTime dateOfBirth)
        {
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            EnrollmentDate = DateTime.Now;
            TotalStudent++;
        }





    }
}