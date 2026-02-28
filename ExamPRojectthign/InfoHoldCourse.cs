
using System.Reflection.Emit;

namespace ExamPRojectthign
{

    internal class InfoHoldCourse
    {
        public static List<Course> Courses = new List<Course>();

        internal void AssignTeacher()
        {
            ViewAll();
            Console.Write("Course Id: ");
            string courseId = Console.ReadLine();

            InfoHoldTeacher.ViewAll();
            Console.Write("Teacher Id: ");
            string teacherId = Console.ReadLine();

            foreach (Course course in Courses)
            {
                if (course.Id == courseId)
                    course.TeacherId = teacherId;
            }
        }

        internal void CreateNewCourse()
        {
            Course course = new Course();
            course.Id = GenerateAccountNumber();

            Console.Write("Course Name: ");
            course.Name = Console.ReadLine();

            Console.Write("Description: ");
            course.Description = Console.ReadLine();

            Courses.Add(course);

            Console.WriteLine("Course added. Id: " + course.Id);
        }

        internal void Delete()
        {
            ViewAll();
            Console.Write("Course Id: ");
            string id = Console.ReadLine();

            Courses.RemoveAll(c => c.Id == id);
        }

        internal void Update()
        {
            ViewAll();
            Console.Write("Course Id: ");
            string id = Console.ReadLine();

            foreach (Course course in Courses)
            {
                if (course.Id == id)
                {
                    Console.Write("New Name: ");
                    course.Name = Console.ReadLine();

                    Console.Write("New Description: ");
                    course.Description = Console.ReadLine();
                }
            }
        }

        internal void ViewAll()
        {
            foreach (Course course in Courses)
            {
                string teacherName = "None";

                foreach (Teacher teacher in InfoHoldTeacher.Teachers)
                {
                    if (teacher.Id == course.TeacherId)
                        teacherName = teacher.Name;
                }

                Console.WriteLine("Id: " + course.Id +
                " | Name: " + course.Name +
                " | Teacher: " + teacherName);
            }
        }

       

        

        public static void ViewAll1(List<Course> courses)
        {
            foreach (Course course in courses)
            {
                string teacherName = "None";

                foreach (Teacher teacher in InfoHoldTeacher.Teachers)
                {
                    if (teacher.Id == course.TeacherId)
                        teacherName = teacher.Name;
                }

                Console.WriteLine("Id: " + course.Id +
                " | Name: " + course.Name +
                " | Teacher: " + teacherName);
            }
        }

        private string GenerateAccountNumber()
        {
            Random randomBankAccountNumber = new Random();
            return randomBankAccountNumber.Next(1000000, 9999999).ToString();
        }


    }
}