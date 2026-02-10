using System;
using System.Collections.Generic;
using System.Linq;

namespace University_Course_Registration_System
{
    
     // =========================
    // Program (Menu-Driven)
    // =========================
    class Program
    {
        static void Main()
        {
            UniversitySystem system = new UniversitySystem();
            bool exit = false;

            Console.WriteLine("Welcome to University Course Registration System");

            while (!exit)
            {
                Console.WriteLine("\n1. Add Course");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Register Student for Course");
                Console.WriteLine("4. Drop Student from Course");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Display Student Schedule");
                Console.WriteLine("7. Display System Summary");
                Console.WriteLine("8. Exit");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    // TODO:
                    // Implement menu handling logic using switch-case
                    // Prompt user inputs
                    // Call appropriate UniversitySystem methods
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Enter course code: ");
                            string code = Console.ReadLine();
                            Console.Write("Enter course name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter credits: ");
                            int credits = int.Parse(Console.ReadLine());
                            string preq = Console.ReadLine();
                            List<string> preqList = preq.Split(", ").ToList();
                            system.AddCourse(code, name, credits, 50, preqList);
                            Console.WriteLine("Course added successfully.");
                            break;

                        case "2":
                            Console.Write("Enter student ID: ");
                            string id = Console.ReadLine();
                            Console.Write("Enter student name: ");
                            string studentName = Console.ReadLine();
                            Console.Write("Enter major: ");
                            string major = Console.ReadLine();
                            string compString = Console.ReadLine();
                            List<string> compList = compString.Split(", ").ToList();
                            system.AddStudent(id, studentName, major, 18, compList);
                            Console.WriteLine("Student added successfully.");
                            break;

                        case "3":
                            Console.Write("Enter student ID: ");
                            string regStudentId = Console.ReadLine();
                            Console.Write("Enter course code: ");
                            string regCourseCode = Console.ReadLine();
                            if (system.RegisterStudentForCourse(regStudentId, regCourseCode))
                                Console.WriteLine("Registration successful.");
                            else
                                Console.WriteLine("Registration failed.");
                            break;

                        case "4":
                            Console.Write("Enter student ID: ");
                            string dropStudentId = Console.ReadLine();
                            Console.Write("Enter course code: ");
                            string dropCourseCode = Console.ReadLine();
                            if (system.DropStudentFromCourse(dropStudentId, dropCourseCode))
                                Console.WriteLine("Drop successful.");
                            else
                                Console.WriteLine("Drop failed.");
                            break;

                        case "5":
                            system.DisplayAllCourses();
                            break;

                        case "6":
                            Console.Write("Enter student ID: ");
                            string scheduleStudentId = Console.ReadLine();
                            system.DisplayStudentSchedule(scheduleStudentId);
                            break;

                        case "7":
                            system.DisplaySystemSummary();
                            break;

                        case "8":
                            exit = true;
                            break;
                        
                        default:
                            Console.WriteLine("invalid choice");
                            break;

                        
                }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}

