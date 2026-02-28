
using System.Reflection.Emit;

namespace ExamPRojectthign
{
    internal class InfoHoldTeacher
    {
        public static  List<Teacher> Teachers = new List<Teacher>();
        internal void CreateNewTeacher()
        {
            Teacher teacher = new Teacher();
            teacher.Id = GenerateAccountNumber();

            Console.Write("Name: ");
            teacher.Name = Console.ReadLine();

            Teachers.Add(teacher);

            Console.WriteLine("Teacher added. Id: " + teacher.Id);
        }

        internal void Delete()
        {
            throw new NotImplementedException();
        }

        internal void Update()
        {
            ViewAll();
            Console.Write("Teacher Id: ");
            string id = Console.ReadLine();

            foreach (Teacher teacher in Teachers)
            {
                if (teacher.Id == id)
                {
                    Console.Write("New Name: ");
                    teacher.Name = Console.ReadLine();
                }
            }
        }

        public static void ViewAll()
        {
            foreach (Teacher teacher in Teachers)
            {
                Console.WriteLine("Id: " + teacher.Id +
                                  " | Name: " + teacher.Name);
            }
        }

        private string GenerateAccountNumber()
        {
            Random randomBankAccountNumber = new Random();
            return randomBankAccountNumber.Next(1000000, 9999999).ToString();
        }

        internal void ViewAll1()
        {
            foreach (Teacher teacher in Teachers)
            {
                Console.WriteLine("Id: " + teacher.Id +
                                  " | Name: " + teacher.Name);
            }
        }
    }
}