






namespace ExamPRojectthign
{
    public class InfoHoldReport
    {
        internal void CoursesByTeacher()
        {
            InfoHoldTeacher.ViewAll();
            Console.Write("Teacher Id: ");
            string id = Console.ReadLine();

            foreach (Course course in InfoHoldCourse.Courses)
            {
                if (course.TeacherId == id)
                {
                    Console.WriteLine(course.Name);
                }
            }
        }

        internal void GradesByCourse()
        {
            
            Console.Write("Course Id: ");
            string id = Console.ReadLine();

            foreach (Grade grade in InfoHoldGrade.Grades)
            {
                if (grade.CourseId == id)
                {
                    Console.WriteLine(grade.Score);
                }
            }
        }

        internal void StudentAverage()
        {
            InfoHoldStudent.ViewAll1();
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            double sum = 0;
            int count = 0;

            foreach (Grade grade in InfoHoldGrade.Grades)
            {
                if (grade.StudentId == id)
                {
                    sum += grade.Score;
                    count++;
                }
            }

            if (count > 0)
                Console.WriteLine("Average: " + (sum / count));
        }

        internal void StudentGrades()
        {
            InfoHoldStudent.ViewAll1();
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            foreach (Grade grade in InfoHoldGrade.Grades)
            {
                if (grade.StudentId == id)
                {
                    foreach (Course course in InfoHoldCourse.Courses)
                    {
                        if (course.Id == grade.CourseId)
                        {
                            Console.WriteLine(course.Name + " | " + grade.Score);
                        }
                    }
                }
            }
        }

        internal void StudentsByCourse()
        {
            
            Console.Write("Course Id: ");
            string courseId = Console.ReadLine();

            foreach (Grade grade in InfoHoldGrade.Grades)
            {
                if (grade.CourseId == courseId)
                {
                    foreach (Student student in InfoHoldStudent.Students)
                    {
                        if (student.Id == grade.StudentId)
                        {
                            Console.WriteLine("Id: " + student.Id +
                                              " | Name: " + student.Name);
                        }
                    }
                }
            }
        }
    }
}