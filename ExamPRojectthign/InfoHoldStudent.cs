
using System.Reflection.Emit;

namespace ExamPRojectthign
{
    
    internal class InfoHoldStudent
    {
        public static List<Student> Students = new List<Student>();
        internal void CreateNewStudent()
        {
            Student student = new Student();
            student.Id = GenerateAccountNumber();

            Console.Write("Name: ");
            student.Name = Console.ReadLine();

            Console.Write("Age: ");
            student.Age = int.Parse(Console.ReadLine());

            

            Console.WriteLine("Student added. Id: " + student.Id);
        }

        internal void Remove()
        {
            ViewAll();
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            Students.RemoveAll(s => s.Id == id);
        }

        internal void Update()
        {
            ViewAll();
            Console.Write("Student Id: ");
            string id = Console.ReadLine();

            foreach (Student student in Students)
            {
                if (student.Id == id)
                {
                    Console.Write("New Name: ");
                    student.Name = Console.ReadLine();

                    Console.Write("New Age: ");
                    student.Age = int.Parse(Console.ReadLine());
                }
            }
        }

        internal void ViewAll()
        {
            foreach (Student student in Students)
            {
                Console.WriteLine("Id: " + student.Id +
                " | Name: " + student.Name +
                " | Age: " + student.Age);
            }
        }

        private string GenerateAccountNumber()
        {
            Random randomBankAccountNumber = new Random();
            return randomBankAccountNumber.Next(1000000, 9999999).ToString();
        }
        public static void ViewAll1()
        {
            foreach (Student student in Students)
            {
                Console.WriteLine("Id: " + student.Id +
                " | Name: " + student.Name +
                " | Age: " + student.Age);
            }
        }
    } 
}