using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
    // =========================
    // University System Class
    // =========================
    public class UniversitySystem
    {
        public Dictionary<string, Course> AvailableCourses { get; private set; }
        public Dictionary<string, Student> Students { get; private set; }

        public UniversitySystem()
        {
            AvailableCourses = new Dictionary<string, Course>();
            Students = new Dictionary<string, Student>();
        }

        public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
        {
            // TODO:
            // 1. Throw ArgumentException if course code exists
            // 2. Create Course object
            // 3. Add to AvailableCourses
            if (AvailableCourses.ContainsKey(code))
            {
                throw new ArgumentException("course already available");
            }
            Course c = new(code, name, credits, maxCapacity, prerequisites);
            AvailableCourses.Add(code, c);

            throw new NotImplementedException();
        }

        public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            // TODO:
            // 1. Throw ArgumentException if student ID exists
            // 2. Create Student object
            // 3. Add to Students dictionary
            if (Students.ContainsKey(id))
            {
                throw new ArgumentException("student already exists");
            }
            Student s = new(id, name, major, maxCredits, completedCourses);
            Students.Add(id, s);
            throw new NotImplementedException();
        }

        public bool RegisterStudentForCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student and course existence
            // 2. Call student.AddCourse(course)
            // 3. Display meaningful messages

            if (AvailableCourses.ContainsKey(courseCode) && Students.ContainsKey(studentId))
            {
                Student s = Students[studentId];
                Course c = AvailableCourses[courseCode];

                s.AddCourse(c);
                Console.WriteLine("course added for the respective student successfully");
                return true;
            }
            return false;
            // throw new NotImplementedException();
        }

        public bool DropStudentFromCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student existence
            // 2. Call student.DropCourse(courseCode)
            if (!Students.ContainsKey(studentId)) return false;

            Student s = Students[studentId];


            s.DropCourse(courseCode);

            throw new NotImplementedException();
        }

        public void DisplayAllCourses()
        {
            // TODO:
            // Display course code, name, credits, enrollment info
            foreach (var item in AvailableCourses)
            {
                string code = item.Key;
                Course c = item.Value;

                Console.WriteLine($"Course code: {code} | Course name: {c.CourseName} | Credits: {c.Credits} | Enrollment info: {c.GetEnrollmentInfo()}");
            }
            return;
            throw new NotImplementedException();
        }

        public void DisplayStudentSchedule(string studentId)
        {
            // TODO:
            // Validate student existence
            // Call student.DisplaySchedule()
            if (Students.ContainsKey(studentId))
            {
                Student s = Students[studentId];
                s.DisplaySchedule();
            }
            throw new NotImplementedException();
        }

        public void DisplaySystemSummary()
        {
            // TODO:
            // Display total students, total courses, average enrollment
            Console.WriteLine("System smmary:");
            int totalStudents = Students.Count;
            int totalCourses = AvailableCourses.Count;
            int totalEnrollments = Students.Values.Sum(s => s.RegisteredCourses.Count);
            int averageEnrollment = totalEnrollments / totalCourses;
            Console.WriteLine($"Total students: {totalStudents}, Total courses: {totalCourses}, Average Enrollment: {averageEnrollment}");
            return;
            throw new NotImplementedException();
        }
    }
}
