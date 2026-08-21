using System;

namespace Assignment3_Q1_StudentUtility
{
    public class StudentUtility
    {
        // Method to calculate percentage
        public static double CalculatePercentage(int obtainedMarks, int totalMarks)
        {
            return (double)obtainedMarks / totalMarks * 100;
        }

        // Method to calculate grade
        public static string CalculateGrade(double percentage)
        {
            if (percentage >= 90)
                return "A+";
            else if (percentage >= 80)
                return "A";
            else if (percentage >= 70)
                return "B+";
            else if (percentage >= 60)
                return "B";
            else if (percentage >= 50)
                return "C";
            else if (percentage >= 40)
                return "D";
            else
                return "F";
        }

        // Method to calculate attendance percentage
        public static double CalculateAttendancePercentage(
            int attendedClasses,
            int totalClasses)
        {
            return (double)attendedClasses / totalClasses * 100;
        }
    }
}

