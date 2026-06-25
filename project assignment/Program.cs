using System;
using System.Collections.Generic;

namespace StudentResultsProcessingSystem
{

    class Student
    {
        public string FullName { get; set; }
        public string StudentId { get; set; }
        public string Programme { get; set; }
        public string Level { get; set; }
        public int[] Scores { get; set; }

        public Student(int numberOfCourses)
        {
            Scores = new int[numberOfCourses];
        }

        public int Total
        {
            get
            {
                int total = 0;
                foreach (int score in Scores)
                {
                    total += score;
                }
                return total;
            }
        }

        public double Average => (double)Total / Scores.Length;

        public string Grade
        {
            get
            {
                double avg = Average;
                if (avg >= 80) return "A";
                if (avg >= 70) return "B";
                if (avg >= 60) return "C";
                if (avg >= 50) return "D";
                return "F";
            }
        }

        public string Status => Average >= 50 ? "Passed" : "Failed";
    }

    class Program
    {
        private const int NumberOfStudents = 3;

        private static readonly string[] CourseNames =
        {
            "Programming with C#",
            "Database Systems",
            "Computer Networks",
            "Web Development",
            "Mathematics for Computing"
        };

        private static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults();
                        break;

                    case "2":
                        ViewStudentReport();
                        break;

                    case "3":
                        Console.WriteLine("Thank you for using the Student Results Processing System.");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please choose 1, 2 or 3.");
                        Console.WriteLine();
                        break;
                }
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
            Console.WriteLine("1. Enter Student Results");
            Console.WriteLine("2. View Student Report");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");
        }

        static void EnterStudentResults()
        {
            students.Clear();

            for (int i = 1; i <= NumberOfStudents; i++)
            {
                Console.WriteLine($"Enter details for Student {i}");
                Console.WriteLine();

                Student student = new Student(CourseNames.Length);

                Console.Write("Enter full name: ");
                student.FullName = Console.ReadLine();

                Console.Write("Enter student ID: ");
                student.StudentId = Console.ReadLine();

                Console.Write("Enter programme: ");
                student.Programme = Console.ReadLine();

                Console.Write("Enter level: ");
                student.Level = Console.ReadLine();

                Console.WriteLine();

                for (int c = 0; c < CourseNames.Length; c++)
                {
                    student.Scores[c] = GetValidScore(CourseNames[c]);
                }

                students.Add(student);
                Console.WriteLine();
            }

            Console.WriteLine("All student results have been recorded successfully.");
            Console.WriteLine();
        }

        static int GetValidScore(string courseName)
        {
            int score;
            bool isValid;

            do
            {
                Console.Write($"Enter score for {courseName}: ");
                string input = Console.ReadLine();

                isValid = int.TryParse(input, out score) && score >= 0 && score <= 100;

                if (!isValid)
                {
                    Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                }
            } while (!isValid);

            return score;
        }

        static void ViewStudentReport()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student results have been entered yet. Please choose option 1 first.");
                Console.WriteLine();
                return;
            }

            Console.WriteLine("===== STUDENT RESULTS REPORT =====");
            Console.WriteLine();

            foreach (Student student in students)
            {
                DisplayStudentReport(student);
            }

            DisplayClassSummary();
        }

        static void DisplayStudentReport(Student student)
        {
            Console.WriteLine($"Student Name: {student.FullName}");
            Console.WriteLine($"Student ID: {student.StudentId}");
            Console.WriteLine($"Programme: {student.Programme}");
            Console.WriteLine($"Level: {student.Level}");
            Console.WriteLine();

            for (int i = 0; i < CourseNames.Length; i++)
            {
                Console.WriteLine($"{CourseNames[i]}: {student.Scores[i]}");
            }

            Console.WriteLine();
            Console.WriteLine($"Total Score: {student.Total}");
            Console.WriteLine($"Average Score: {student.Average:F1}");
            Console.WriteLine($"Grade: {student.Grade}");
            Console.WriteLine($"Status: {student.Status}");
            Console.WriteLine(new string('-', 45));
            Console.WriteLine();
        }

        static void DisplayClassSummary()
        {
            Student best = students[0];
            Student lowest = students[0];
            double totalOfAverages = 0;

            foreach (Student student in students)
            {
                if (student.Average > best.Average)
                {
                    best = student;
                }

                if (student.Average < lowest.Average)
                {
                    lowest = student;
                }

                totalOfAverages += student.Average;
            }

            double classAverage = totalOfAverages / students.Count;

            Console.WriteLine("===== CLASS SUMMARY =====");
            Console.WriteLine($"Best Student: {best.FullName} (Average: {best.Average:F1})");
            Console.WriteLine($"Lowest Average: {lowest.FullName} (Average: {lowest.Average:F1})");
            Console.WriteLine($"Class Average: {classAverage:F1}");
            Console.WriteLine();
        }
    }
}