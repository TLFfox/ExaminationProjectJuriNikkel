
namespace ExamPRojectthign
{
    internal class Menu
    {
        private InfoHoldStudent infoHoldStudent = new InfoHoldStudent();
        private InfoHoldTeacher infoHoldTeacher = new InfoHoldTeacher();
        private InfoHoldCourse infoHoldCourse = new InfoHoldCourse();
        private InfoHoldGrade infoHoldGrade = new InfoHoldGrade();
        private InfoHoldReport infoHoldReport = new InfoHoldReport();
        internal void Start()
        {
            String userChoice = ""; // variable / container to hold user input

            Console.WriteLine("\nWelcome to the EXAM SYSTEM");
            Console.WriteLine(
                " 1. Student Menu \n " +
                "2. Teacher Menu \n " +
                "3. Course Menu \n " +
                "4. Grades Menu \n " +
                "5. Report Menu \n" +
                "6. Exit \n " +
                "\n Choose an option: ");
            userChoice = Console.ReadLine();
            //Check if the user entered any of the options we support
            switch (userChoice)
            {
                case "1":
                    Console.WriteLine("||| Student Menu");
                    this.showLoggedInMenu1();
                    break;
                case "2":
                    Console.WriteLine("||| Teacher Menu");
                    this.showLoggedInMenu2();
                    break;
                case "3":
                    Console.WriteLine("||| Course Menu");
                    this.showLoggedInMenu3();
                    break;
                case "4":
                    Console.WriteLine("||| Grades Menu");
                    this.showLoggedInMenu4();
                    break;
                case "5":
                    Console.WriteLine("||| Report Menu");
                    this.showLoggedInMenu5();
                    break;
                case "6":
                    Console.WriteLine("|| Application Exited, have a nice day. ||");
                    return;
                default:
                    Console.WriteLine("Please choose a valid option");

                    break;
            }
            //this is similar to loops, its called a recurrsion
            // it means a method is calling to itself continously until some condition stops it.
            this.Start();
        }
        private void showLoggedInMenu1()
        {
            String userChoice = "";
            Console.WriteLine("StudentMenu" +
                "\n1. View List" +
                "\n2. Add Student" +
                "\n3. Edit Student" +
                "\n4. Delete Student" +
                "\n5. Go back" +
                "\n\n Choose an option:");
            userChoice = Console.ReadLine();

            switch (userChoice)
            {
                case "1":
                    // use account controller to display list
                    Console.WriteLine("()()() Viewing List ()()()");
                    this.infoHoldStudent.ViewAll();
                    this.showLoggedInMenu1();
                    break;
                case "2":
                    // use account controller to add a new student
                    this.infoHoldStudent.CreateNewStudent();
                    this.showLoggedInMenu1();
                    break;
                case "3":
                    // use account controller to add a new student
                    this.infoHoldStudent.Update();
                    this.showLoggedInMenu1();
                    break;
                case "4":
                    // use account controller to add a new student
                    this.infoHoldStudent.Remove();
                    this.showLoggedInMenu1();
                    break;
                case "5":
                    // use account controller to go back to the first menu

                    break;
                default:
                    Console.WriteLine("Input Invalid, Try again.");
                    this.showLoggedInMenu1();
                    break;
            }
        }
        private void showLoggedInMenu2()
        {
            String userChoice = "";
            Console.WriteLine("TeacherMenu" +
                "\n1. View List" +
                "\n2. Add Teacher" +
                "\n3. Edit Teacher" +
                "\n4. Remove Teacher" +
                "\n5. Go back" +
                "\n\n Choose an option:");
            userChoice = Console.ReadLine();

            switch (userChoice)
            {
                case "1":
                    // use account controller to display list
                    Console.WriteLine("()()() Viewing List ()()()");
                    this.infoHoldTeacher.ViewAll1();
                    this.showLoggedInMenu2();
                    break;                
                case "2":
                    // use account controller to add a new teacher
                    this.infoHoldTeacher.CreateNewTeacher();
                    this.showLoggedInMenu2();
                    break;
                case "3":
                    // use account controller to edit a new teacher
                    this.infoHoldTeacher.Update();
                    this.showLoggedInMenu2();
                    break;
                case "4":
                    // use account controller to add a new teacher
                    this.infoHoldTeacher.Delete();
                    this.showLoggedInMenu2();
                    break;
                case "5":
                    // use account controller to go back to the first menu

                    break;
                default:
                    Console.WriteLine("Input Invalid, Try again.");
                    this.showLoggedInMenu2();
                    break;
            }
        }
        private void showLoggedInMenu3()
        {
            String userChoice = "";
            Console.WriteLine("CourseMenu" +
                "\n1. View Courses" +
                "\n2. Add Course" +
                "\n3. Edit Course" +
                "\n4. Assign Teacher" +
                "\n5. Remove Course" +
                "\n6. Go back" +
                "\n\n Choose an option:");
            userChoice = Console.ReadLine();

            switch (userChoice)
            {
                case "1":
                    // use account controller to display studen info
                    Console.WriteLine("()()()Course info: ()()()");
                    infoHoldCourse.ViewAll();
                    this.showLoggedInMenu3();
                    break;
                case "2":
                    // use account controller to add a new student
                    this.infoHoldCourse.CreateNewCourse();
                    this.showLoggedInMenu3();
                    break;
                case "3":
                    // use account controller to add a new student
                    this.infoHoldCourse.Update();
                    this.showLoggedInMenu3();
                    break;
                case "4":
                    // use account controller to add a new student
                    this.infoHoldCourse.AssignTeacher();
                    this.showLoggedInMenu3();
                    break;
                case "5":
                    // use account controller to add a new student
                    this.infoHoldCourse.Delete();
                    this.showLoggedInMenu3();
                    break;
                case "6":
                    // use account controller to go back to the first menu

                    break;
                default:
                    Console.WriteLine("Input Invalid, Try again.");
                    this.showLoggedInMenu3();
                    break;
            }
        }
        private void showLoggedInMenu4()
        {
            String userChoice = "";
            Console.WriteLine("GradeMenu" +
                "\n1. View Grades" +
                "\n2. Add Grade" +
                "\n3. Edit Grade" +                
                "\n4. Remove Grade" +
                "\n5. Go back" +
                "\n\n Choose an option:");
            userChoice = Console.ReadLine();

            switch (userChoice)
            {
                case "1":
                    // use account controller to display studen info
                    Console.WriteLine("()()()Grades info: ()()()");
                    infoHoldGrade.ViewAll();
                    showLoggedInMenu4();
                    break;
                case "2":
                    // use account controller to add a new student
                    infoHoldGrade.CreateNewGrade();
                    showLoggedInMenu4();
                    break;
                case "3":
                    // use account controller to add a new student
                    infoHoldGrade.Update();
                    showLoggedInMenu4();
                    break;
                case "4":
                    // use account controller to add a new student
                    infoHoldGrade.Remove();
                    showLoggedInMenu4();
                    break;                
                case "5":
                    // use account controller to go back to the first menu

                    break;
                default:
                    Console.WriteLine("Input Invalid, Try again.");
                    showLoggedInMenu4();
                    break;
            }
        }
        private void showLoggedInMenu5()
        {
            String userChoice = "";
            Console.WriteLine("ReportMenu" +
                "\n1. View Student Grades" +
                "\n2. view Teacher Courses" +
                "\n3. View students by Course" +
                "\n4. View Grades by Course" +
                "\n5. Student Average" +
                "\n6. Go back" +
                "\n\n Choose an option:");
            userChoice = Console.ReadLine();

            switch (userChoice)
            {
                case "1":
                    // use account controller to display studen info
                    Console.WriteLine("()()() Student Grades info: ()()()");
                    infoHoldReport.StudentGrades();
                    this.showLoggedInMenu5();
                    break;
                case "2":
                    // use account controller to add a new student
                    Console.WriteLine("()()() Teacher Courses info: ()()()");
                    infoHoldReport.CoursesByTeacher();
                    this.showLoggedInMenu5();
                    break;
                case "3":
                    // use account controller to add a new student
                    Console.WriteLine("()()() Students by Course info: ()()()");
                    infoHoldReport.StudentsByCourse();
                    this.showLoggedInMenu5();
                    break;
                case "4":
                    // use account controller to add a new student
                    Console.WriteLine("()()() Grades by Course info: ()()()");
                    infoHoldReport.GradesByCourse();
                    this.showLoggedInMenu5();
                    break;
                case "5":
                    // use account controller to add a new student
                    Console.WriteLine("()()() Student average info: ()()()");
                    infoHoldReport.StudentAverage();
                    this.showLoggedInMenu5();
                    break;
                case "6":
                    // use account controller to go back to the first menu

                    break;
                default:
                    Console.WriteLine("Input Invalid, Try again.");
                    this.showLoggedInMenu5();
                    break;
            }
        }
    }
}