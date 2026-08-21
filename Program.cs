using System;

namespace Assignment3_Q1_StudentUtility
{
    class Program
    {
        static void Main(string[] args)
        {
            int obtainedMarks = 450;
            int totalMarks = 500;

            int attendedClasses = 85;
            int totalClasses = 100;

            // Calling methods without creating an object
            double percentage =
                StudentUtility.CalculatePercentage(
                    obtainedMarks,
                    totalMarks);

            string grade =
                StudentUtility.CalculateGrade(percentage);

            double attendance =
                StudentUtility.CalculateAttendancePercentage(
                    attendedClasses,
                    totalClasses);

            Console.WriteLine("Student Result");
            Console.WriteLine("----------------------");
            Console.WriteLine("Obtained Marks: " + obtainedMarks);
            Console.WriteLine("Total Marks: " + totalMarks);
            Console.WriteLine("Percentage: " + percentage + "%");
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("Attendance: " + attendance + "%");

            Console.ReadLine();
        }
    }
}